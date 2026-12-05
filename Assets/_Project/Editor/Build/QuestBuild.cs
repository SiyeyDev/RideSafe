using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// APK de Quest para validar en el visor (-executeMethod QuestBuild.Run). Usa las escenas de
/// EditorBuildSettings y los ajustes del proyecto tal cual: no toca XR ni Player Settings.
/// Salida: Builds/Quest/RideSafe.apk (fuera de Assets, ignorada por git).
/// </summary>
public static class QuestBuild
{
    public const string Output = "Builds/Quest/RideSafe.apk";

    public static void Run()
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        var options = new BuildPlayerOptions
        {
            scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
            locationPathName = Output,
            target = BuildTarget.Android,
            targetGroup = BuildTargetGroup.Android,
            options = BuildOptions.None,
        };
        BuildReport report = BuildPipeline.BuildPlayer(options);
        Debug.Log("[QuestBuild] " + report.summary.result + " " + report.summary.totalSize / (1024 * 1024) + " MB, "
                  + report.summary.totalErrors + " errores, " + report.summary.totalTime);
        if (Application.isBatchMode)
            EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
    }
}
