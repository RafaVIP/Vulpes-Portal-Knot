using UnityEditor;
using UnityEditor.Build.Reporting;
using System.Linq;
using System.IO;

public static class BuildScript
{
    public static void BuildWebGL()
    {
        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        if (scenes.Length != 14 || !File.Exists("Assets/StreamingAssets/net-config.json"))
            throw new System.Exception("Faltan escenas o configuración");
        var report = BuildPipeline.BuildPlayer(scenes, "../builds/webgl-local", BuildTarget.WebGL, BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded) throw new System.Exception("WebGL falló");
    }
}
