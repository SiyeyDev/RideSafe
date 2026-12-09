using UnityEditor;
using UnityEngine;

namespace CachacosInteractive.Traffic.Editor
{
    /// <summary>
    /// Scene-view editing for any <see cref="IEditablePolyline"/>:
    /// drag the handles to move points, Shift+Click to append a point, Ctrl+Click (Cmd on macOS) to delete the nearest one.
    /// </summary>
    public static class PolylineEditorUtility
    {
        public static void OnSceneGUI(IEditablePolyline target, Object undoTarget, Color color)
        {
            var pts = target.EditablePoints;
            var tr = target.Transform;
            Handles.color = color;

            for (int i = 0; i < pts.Count; i++)
            {
                Vector3 world = tr.TransformPoint(pts[i]);
                float size = HandleUtility.GetHandleSize(world) * 0.08f;
                if (i < pts.Count - 1) Handles.DrawAAPolyLine(4f, world, tr.TransformPoint(pts[i + 1]));
                Handles.Label(world + Vector3.up * size * 3f, i.ToString());

                EditorGUI.BeginChangeCheck();
                Vector3 moved = Handles.FreeMoveHandle(world, size, Vector3.zero, Handles.SphereHandleCap);
                if (EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(undoTarget, "Move Point");
                    moved.y = world.y; // keep height; use the inspector or 'Snap To Ground' to change it
                    pts[i] = tr.InverseTransformPoint(moved);
                    target.NotifyPointsChanged();
                    EditorUtility.SetDirty(undoTarget);
                }
            }

            var e = Event.current;
            if (e.type == EventType.MouseDown && e.button == 0 && (e.shift || EditorGUI.actionKey))
            {
                Vector3 hitPoint;
                if (!MouseToWorld(e.mousePosition, pts.Count > 0 ? tr.TransformPoint(pts[pts.Count - 1]).y : tr.position.y, out hitPoint))
                    return;

                Undo.RecordObject(undoTarget, e.shift ? "Add Point" : "Remove Point");
                if (e.shift)
                {
                    pts.Add(tr.InverseTransformPoint(hitPoint));
                }
                else if (pts.Count > 2)
                {
                    int nearest = 0;
                    float best = float.MaxValue;
                    for (int i = 0; i < pts.Count; i++)
                    {
                        float d = (tr.TransformPoint(pts[i]) - hitPoint).sqrMagnitude;
                        if (d < best) { best = d; nearest = i; }
                    }
                    pts.RemoveAt(nearest);
                }
                target.NotifyPointsChanged();
                EditorUtility.SetDirty(undoTarget);
                e.Use();
            }

            if (e.type == EventType.Layout && (e.shift || EditorGUI.actionKey))
                HandleUtility.AddDefaultControl(GUIUtility.GetControlID(FocusType.Passive));
        }

        static bool MouseToWorld(Vector2 mouse, float fallbackY, out Vector3 point)
        {
            var ray = HandleUtility.GUIPointToWorldRay(mouse);
            if (Physics.Raycast(ray, out var hit, 5000f, ~0, QueryTriggerInteraction.Ignore))
            {
                point = hit.point;
                return true;
            }
            var plane = new Plane(Vector3.up, new Vector3(0f, fallbackY, 0f));
            if (plane.Raycast(ray, out float enter))
            {
                point = ray.GetPoint(enter);
                return true;
            }
            point = default;
            return false;
        }

        /// <summary>Raycasts every point down onto colliders and sets its height.</summary>
        public static void SnapToGround(IEditablePolyline target, Object undoTarget, float lift = 0.05f)
        {
            Undo.RecordObject(undoTarget, "Snap To Ground");
            var pts = target.EditablePoints;
            var tr = target.Transform;
            for (int i = 0; i < pts.Count; i++)
            {
                Vector3 w = tr.TransformPoint(pts[i]);
                if (Physics.Raycast(w + Vector3.up * 50f, Vector3.down, out var hit, 200f, ~0, QueryTriggerInteraction.Ignore))
                    pts[i] = tr.InverseTransformPoint(hit.point + Vector3.up * lift);
            }
            target.NotifyPointsChanged();
            EditorUtility.SetDirty(undoTarget);
        }

        public static void Reverse(IEditablePolyline target, Object undoTarget)
        {
            Undo.RecordObject(undoTarget, "Reverse Points");
            target.EditablePoints.Reverse();
            target.NotifyPointsChanged();
            EditorUtility.SetDirty(undoTarget);
        }

        public static void PointsHelp()
        {
            EditorGUILayout.HelpBox("Escena: arrastra los puntos. Shift+Clic agrega un punto al final. Ctrl+Clic borra el punto más cercano.", MessageType.None);
        }
    }
}
