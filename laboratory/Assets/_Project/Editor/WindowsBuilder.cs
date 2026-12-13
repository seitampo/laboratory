using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using System.Linq;
namespace Lab.Editor
{
    public sealed partial class Chamber01Builder
    {
        [MenuItem("Lab/Build Windows")]
        public static void WinBuild()=>PackageWindows("Builds");
        [MenuItem("Lab/Build Preview")]
        public static void PreviewBuild()=>PackageWindows("Builds/Preview");
        static void PackageWindows(string output){
            {
                var scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray();
                var root=System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath,"../../",output));
                var folder=System.IO.Path.Combine(root,"LaboratoryDelta");
                System.IO.Directory.CreateDirectory(folder);
                string stamp=root+"/BuildStatus.log";
                System.IO.File.WriteAllText(stamp,"Building\n"+string.Join("\n",scenes));
                try{
                    var report=BuildPipeline.BuildPlayer(scenes,folder+"/LaboratoryDelta.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
                    var result=report.summary;
                    System.IO.File.AppendAllText(stamp,$"\n{result.result} errors={result.totalErrors} warnings={result.totalWarnings} bytes={result.totalSize}\n");
                    if(result.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)return;
                    string zip=root+"/LaboratoryDelta_Windows.zip";
                    string temp=zip+".tmp";
                    if(System.IO.File.Exists(temp))System.IO.File.Delete(temp);
                    using(var archive=System.IO.Compression.ZipFile.Open(temp,System.IO.Compression.ZipArchiveMode.Create)){
                        foreach(var file in System.IO.Directory.EnumerateFiles(folder,"*",System.IO.SearchOption.AllDirectories)){
                            var relative=System.IO.Path.GetRelativePath(root,file).Replace('\\','/');
                            if(relative.Contains("BackUpThisFolder_ButDontShipItWithYourGame")||relative.Contains("DoNotShip"))continue;
                            System.IO.Compression.ZipFileExtensions.CreateEntryFromFile(archive,file,relative,System.IO.Compression.CompressionLevel.Optimal);
                        }
                    }
                    if(System.IO.File.Exists(zip))System.IO.File.Replace(temp,zip,null);else System.IO.File.Move(temp,zip);
                    System.IO.File.AppendAllText(stamp,"ZIP "+new System.IO.FileInfo(zip).Length);
                }catch(System.Exception e){System.IO.File.AppendAllText(stamp,e.ToString());Debug.LogException(e);}
            };
        }
        [MenuItem("Lab/Build MainMenu")]
        public static void MenuScene()=>new Chamber01Builder().MenuRoom();
    }
}
