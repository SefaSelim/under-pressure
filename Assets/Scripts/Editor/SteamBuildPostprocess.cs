using System.IO;
using UnderPressure.Multiplayer;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace UnderPressure.EditorTools
{
    /// <summary>
    /// Writes <c>steam_appid.txt</c> (the app id from <see cref="SteamSettings"/>, 480 = Spacewar) next to a built
    /// Windows exe, so the build starts Steam outside the Steam library.
    /// </summary>
    public sealed class SteamBuildPostprocess : IPostprocessBuildWithReport
    {
        public int callbackOrder => 0;

        public void OnPostprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.StandaloneWindows64 && report.summary.platform != BuildTarget.StandaloneWindows)
                return;
            string folder = Path.GetDirectoryName(report.summary.outputPath);
            if (string.IsNullOrEmpty(folder))
                return;
            File.WriteAllText(Path.Combine(folder, "steam_appid.txt"), SteamSettings.Active.appId.ToString());
        }
    }
}
