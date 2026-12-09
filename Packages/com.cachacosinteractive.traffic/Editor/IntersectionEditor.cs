using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace CachacosInteractive.Traffic.Editor
{
    [CustomEditor(typeof(Intersection))]
    public class IntersectionEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var ix = (Intersection)target;
            EditorGUILayout.Space();
            EditorGUILayout.HelpBox(
                "1) Termina los carriles de entrada DENTRO del radio (cerca del centro) y empieza los de salida dentro del radio.\n" +
                "2) Pulsa 'Generar conectores'. 3) Asigna semáforo y grupo en la Stop Line de cada carril de entrada.",
                MessageType.Info);
            if (GUILayout.Button("Generar conectores")) Generate(ix);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Recalcular conflictos"))
                {
                    Undo.RecordObject(ix, "Recompute Conflicts");
                    ix.RecomputeConflicts();
                }
                if (GUILayout.Button("Borrar conectores")) Clear(ix);
            }
            EditorGUILayout.LabelField($"Conectores: {ix.Connectors.Count}   Conflictos: {ix.Conflicts.Count}");
        }

        public static void Generate(Intersection ix)
        {
            Undo.IncrementCurrentGroup();
            Clear(ix);
            var lanes = SceneQueries.AllLanes();
            lanes.RemoveAll(l => l == null || l.isConnector);
            foreach (var l in lanes) Undo.RecordObject(l, "Generate Connectors");
            Undo.RecordObject(ix, "Generate Connectors");
            var created = IntersectionBuilder.GenerateConnectors(ix, lanes);
            foreach (var c in created) Undo.RegisterCreatedObjectUndo(c.gameObject, "Generate Connectors");
            Debug.Log($"[Cachacos Traffic] '{ix.name}': {created.Count} conectores, {ix.Conflicts.Count} conflictos.", ix);
        }

        static void Clear(Intersection ix)
        {
            var old = new List<TrafficLane>(ix.Connectors);
            foreach (var lane in SceneQueries.AllLanes())
            {
                if (lane.next.Exists(n => n == null || old.Contains(n)))
                {
                    Undo.RecordObject(lane, "Clear Connectors");
                    lane.next.RemoveAll(n => n == null || old.Contains(n));
                }
            }
            foreach (var c in old) if (c != null) Undo.DestroyObjectImmediate(c.gameObject);
            Undo.RecordObject(ix, "Clear Connectors");
            ix.SetConnectors(new List<TrafficLane>());
        }

        void OnSceneGUI()
        {
            var ix = (Intersection)target;
            Handles.color = new Color(0.3f, 0.8f, 1f, 0.8f);
            EditorGUI.BeginChangeCheck();
            float r = Handles.RadiusHandle(Quaternion.identity, ix.transform.position, ix.radius);
            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(ix, "Intersection Radius");
                ix.radius = r;
            }
        }
    }
}
