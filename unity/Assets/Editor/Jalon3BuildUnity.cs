using UnityEditor;
using UnityEditor.Build.Reporting;

namespace ProjetComparaison.Editor
{
    public static class Jalon3BuildUnity
    {
        private static readonly string[] Scenes =
        {
            "Assets/Scenes/SampleScene.unity",
            "Assets/Scenes/TerrainDetail.unity"
        };

        [MenuItem("Projet/Build Jalon 3/Windows")]
        public static void BuildWindows()
        {
            Build(BuildTarget.StandaloneWindows64, "Builds/Windows/FootballTerrain.exe");
        }

        [MenuItem("Projet/Build Jalon 3/Web")]
        public static void BuildWeb()
        {
            Build(BuildTarget.WebGL, "Builds/Web");
        }

        private static void Build(BuildTarget target, string output)
        {
            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = Scenes,
                locationPathName = output,
                target = target,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new System.Exception("Build Unity échouée : " + report.summary.result);

            UnityEngine.Debug.Log(
                $"[BUILD UNITY] {target}: {report.summary.totalSize} octets, " +
                $"durée={report.summary.totalTime.TotalSeconds:F1}s"
            );
        }
    }
}
