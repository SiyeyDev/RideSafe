using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace CachacosInteractive.Traffic.Editor
{
    [CustomEditor(typeof(TrafficLane))]
    [CanEditMultipleObjects]
    public class TrafficLaneEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var lane = (TrafficLane)target;
            lane.NotifyPointsChanged();
            EditorGUILayout.Space();
            EditorGUILayout.LabelField($"Largo: {lane.Path.Length:0.0} m   Puntos: {lane.EditablePoints.Count}   Siguientes: {lane.next.Count}");
            PolylineEditorUtility.PointsHelp();

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Invertir sentido")) PolylineEditorUtility.Reverse(lane, lane);
                if (GUILayout.Button("Pegar al suelo")) PolylineEditorUtility.SnapToGround(lane, lane);
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Crear carril opuesto")) CreateOpposite(lane);
                if (GUILayout.Button("Vaciar 'next'"))
                {
                    Undo.RecordObject(lane, "Clear Next");
                    lane.next.Clear();
                }
            }
            if (GUILayout.Button("Auto-conectar todos los carriles de la escena"))
            {
                var lanes = SceneQueries.AllLanes();
                foreach (var l in lanes) Undo.RecordObject(l, "Auto Connect Lanes");
                int n = LaneAutoConnector.ConnectAll(lanes);
                Debug.Log($"[Cachacos Traffic] {n} conexiones nuevas entre carriles.");
            }
        }

        void OnSceneGUI()
        {
            var lane = (TrafficLane)target;
            PolylineEditorUtility.OnSceneGUI(lane, lane, lane.isConnector ? Color.cyan : Color.yellow);
        }

        static void CreateOpposite(TrafficLane lane)
        {
            var go = new GameObject(lane.name + " (opuesto)");
            Undo.RegisterCreatedObjectUndo(go, "Create Opposite Lane");
            go.transform.SetParent(lane.transform.parent, false);
            go.transform.position = lane.transform.position;
            var opposite = Undo.AddComponent<TrafficLane>(go);
            opposite.speedLimitKmh = lane.speedLimitKmh;
            opposite.priority = lane.priority;

            // Offset to the LEFT of the original direction by 3.5 m (right-hand traffic) and reverse the order.
            var path = lane.Path;
            var pts = new List<Vector3>();
            for (int i = path.Count - 1; i >= 0; i--)
            {
                float d = path.ClosestDistance(path[i], out _);
                path.Sample(d, out var p, out var t);
                Vector3 left = -Vector3.Cross(Vector3.up, t).normalized;
                pts.Add(p + left * 3.5f);
            }
            opposite.SetWorldPoints(pts);
            Selection.activeGameObject = go;
        }
    }
}
