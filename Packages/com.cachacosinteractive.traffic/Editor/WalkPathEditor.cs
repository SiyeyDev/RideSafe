using CachacosInteractive.Traffic.Pedestrians;
using UnityEditor;
using UnityEngine;

namespace CachacosInteractive.Traffic.Editor
{
    [CustomEditor(typeof(WalkPath))]
    [CanEditMultipleObjects]
    public class WalkPathEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var w = (WalkPath)target;
            w.NotifyPointsChanged();
            EditorGUILayout.Space();
            EditorGUILayout.LabelField($"Largo: {w.Path.Length:0.0} m   Conexiones: {w.connections.Count}");
            PolylineEditorUtility.PointsHelp();
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Invertir")) PolylineEditorUtility.Reverse(w, w);
                if (GUILayout.Button("Pegar al suelo")) PolylineEditorUtility.SnapToGround(w, w);
            }
            if (GUILayout.Button("Auto-conectar todas las veredas de la escena"))
            {
                var paths = SceneQueries.AllWalkPaths();
                foreach (var p in paths) Undo.RecordObject(p, "Auto Connect Walk Paths");
                int n = WalkPathAutoConnector.ConnectAll(paths);
                Debug.Log($"[Cachacos Traffic] {n} conexiones nuevas entre veredas.");
            }
            if (w.GetComponent<Crosswalk>() == null && GUILayout.Button("Convertir en cruce peatonal (Crosswalk)"))
            {
                var cw = Undo.AddComponent<Crosswalk>(w.gameObject);
                cw.AutoDetectLanes(SceneQueries.AllLanes());
            }
        }

        void OnSceneGUI()
        {
            var w = (WalkPath)target;
            PolylineEditorUtility.OnSceneGUI(w, w, w.GetComponent<Crosswalk>() != null ? Color.white : Color.green);
        }
    }

    [CustomEditor(typeof(Crosswalk))]
    public class CrosswalkEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var cw = (Crosswalk)target;
            if (GUILayout.Button("Detectar carriles que cruza"))
            {
                Undo.RecordObject(cw, "Detect Crossed Lanes");
                int n = cw.AutoDetectLanes(SceneQueries.AllLanes());
                Debug.Log($"[Cachacos Traffic] Cruce '{cw.name}': {n} carriles detectados.");
            }
            if (cw.crossedLanes.Count == 0)
                EditorGUILayout.HelpBox("Sin carriles: los autos no cederán el paso en este cruce.", MessageType.Warning);
        }
    }
}
