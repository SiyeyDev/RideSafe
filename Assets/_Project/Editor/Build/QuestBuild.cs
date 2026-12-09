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

    public static void Run() =>
        ExitIfBatch(Build(EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(), Output));

    /// <summary>
    /// Mismo build con otra lista de escenas, sin pasar por EditorBuildSettings. No cierra el editor:
    /// quien llama puede restaurar lo suyo antes de ExitIfBatch.
    /// </summary>
    public static bool Build(string[] scenes, string output)
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = output,
            target = BuildTarget.Android,
            targetGroup = BuildTargetGroup.Android,
            options = BuildOptions.None,
        };
        BuildReport report = BuildPipeline.BuildPlayer(options);
        Debug.Log("[QuestBuild] " + report.summary.result + " " + report.summary.totalSize / (1024 * 1024) + " MB, "
                  + report.summary.totalErrors + " errores, " + report.summary.totalTime);
        return report.summary.result == BuildResult.Succeeded;
    }

    public static void ExitIfBatch(bool succeeded)
    {
        if (Application.isBatchMode)
            EditorApplication.Exit(succeeded ? 0 : 1);
    }
}
