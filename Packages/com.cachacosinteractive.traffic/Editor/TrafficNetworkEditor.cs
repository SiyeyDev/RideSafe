using System.Collections.Generic;
using CachacosInteractive.Traffic.Pedestrians;
using UnityEditor;
using UnityEngine;

namespace CachacosInteractive.Traffic.Editor
{
    [CustomEditor(typeof(TrafficNetwork))]
    public class TrafficNetworkEditor : UnityEditor.Editor
    {
        List<string> _report;

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            EditorGUILayout.Space();
            if (GUILayout.Button("1. Auto-conectar carriles")) ToolsMenu.AutoConnectLanes();
            if (GUILayout.Button("2. Generar conectores de todas las intersecciones")) ToolsMenu.GenerateAllIntersections();
            if (GUILayout.Button("3. Auto-conectar veredas y detectar carriles de los cruces")) ToolsMenu.ConnectPedestrianNetwork();
            if (GUILayout.Button("4. Validar")) _report = ToolsMenu.ValidateOpenScene(logToConsole: false);

            if (_report != null)
            {
                if (_report.Count == 0) EditorGUILayout.HelpBox("Red válida: sin errores ni advertencias.", MessageType.Info);
                foreach (var line in _report)
                    EditorGUILayout.HelpBox(line, line.StartsWith("ERROR") ? MessageType.Error : MessageType.Warning);
            }
        }
    }
}
