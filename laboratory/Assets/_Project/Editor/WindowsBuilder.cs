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
        public static void WinBuild(){
            {
                var scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray();
                var root=System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath,"../../Builds"));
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
        LabMenu Interface(bool pause){
            var root=Rect(pause?"PauseMenu":"Navigation",null,Vector2.zero,.5f);
            var canvas=root.gameObject.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=92;
            var scaler=root.gameObject.AddComponent<UnityEngine.UI.CanvasScaler>();scaler.uiScaleMode=UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new(1920,1080);scaler.matchWidthOrHeight=.45f;
            root.gameObject.AddComponent<UnityEngine.UI.GraphicRaycaster>();
            var m=root.gameObject.AddComponent<LabMenu>();m.mixer=AssetDatabase.LoadAssetAtPath<UnityEngine.Audio.AudioMixer>(Root+"Audio/Main.mixer");
            var panel=Plate(root,"Navigation panel",.5f,680,924);
            panel.anchoredPosition=new(pause?0:-474,0);m.panel=panel.gameObject;
            UI(panel,"Facility",new(540,44),.93f,mono,20,"NIS  /  GAMEJAM     2026").color=new(.31f,.81f,.94f);
            m.heading=UI(panel,"Logo",new(580,116),.823f,bold,77,pause?"ПАУЗА":"Laboratory <color=#38DCFF>Δ</color>");
            var stripe=Rect("Line",panel,new(536,2),.738f);
            stripe.gameObject.AddComponent<UnityEngine.UI.Image>().color=new(.23f,.81f,.94f);
            m.rows=new UnityEngine.UI.Button[7];m.labels=new TMPro.TMP_Text[7];
            for(int i=0;i<7;i++){
                var row=Rect("Option "+i,panel,new(540,69),.664f-i*.092f);
                var img=row.gameObject.AddComponent<UnityEngine.UI.Image>();
                var button=m.rows[i]=row.gameObject.AddComponent<UnityEngine.UI.Button>();button.targetGraphic=img;
                var c=button.colors;c.normalColor=new(.105f,.158f,.2f,.84f);c.highlightedColor=new(.06f,.44f,.58f);c.selectedColor=c.normalColor;
                c.disabledColor=new(.08f,.1f,.13f);c.pressedColor=new(.12f,.6f,.73f);c.fadeDuration=.13f;button.colors=c;
                var text=m.labels[i]=UI(row,"Action",new(468,62),.5f,semi,31);text.alignment=TMPro.TextAlignmentOptions.Left;
                var arrow=UI(row,"More",new(50,60),.5f,mono,26,"›");arrow.rectTransform.anchoredPosition=new(230,0);arrow.color=Color.cyan;
            }
            return m;
        }
        void MenuRoom(){
            if(SceneManager.GetActiveScene().isDirty)throw new System.Exception("Save first");
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            Materials();Style();Folder("Resources");
            var pause=Interface(true);pause.panel.SetActive(false);
            PrefabUtility.SaveAsPrefabAsset(pause.gameObject,Root+"Resources/PauseMenu.prefab");Object.DestroyImmediate(pause.gameObject);
            var m=Interface(false);m.Show(0);
            room=new GameObject("Atrium").transform;
            var cam=Obj("Main Camera",room,new(0,2,-4.4f));cam.tag="MainCamera";cam.AddComponent<Camera>().fieldOfView=56;
            cam.AddComponent<AudioListener>();m.fly=cam.transform;
            for(int x=-5;x<=5;x+=2)for(int z=-5;z<=5;z+=2){
                Piece(x==1?"FloorGrate_2x2":"Floor_2x2",new(x,0,z));Piece("Ceiling_2x2",new(x,6,z));}
            for(int y=0;y<6;y+=3)for(int i=-5;i<=5;i+=2){
                Kit("Wall_2x3",new(i,y,6));Kit("Wall_2x3",new(6,y,i),90);Kit("Wall_2x3",new(-6,y,i),-90);}
            for(int j=-4;j<6;j+=2){
                Piece("Pipe_2m",new(j,4.85f,5.6f));Piece("Railing_2m",new(j,0,3.9f));}
            Spawn("Kit/LampNormal",room,new(2,6,1));Spawn("Kit/LampFlicker",room,new(-4,6,4));
            Box("Lintel",new(0,5,2),new(10,.36f,1),"Steel",room);
            ModelAt("Shared/AIEye",new(.9f,4.85f,2));
            Box("Relay",new(.62f,1.47f,4.98f),new(4.6f,2.93f,.43f),"Ink",room);
            Label(room,"Δ",new(.62f,1.59f,4.71f),2.05f,Color.cyan);
            Glow(new(1,2,3.6f),"CyanGlow",8,6);Glow(new(4,1,1),"Orange",4);
            Prop("Crate",new(3,0,1));Prop("Cable",new(2,.02f,.6f));Fx("Dust",room,new(1,2,2));
            RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new(.27f,.36f,.52f);
            var v=room.gameObject.AddComponent<Volume>();v.isGlobal=true;v.sharedProfile=AssetDatabase.LoadAssetAtPath<VolumeProfile>(Root+"Settings/LabVolume.asset");
            sceneName="MainMenu";End();
            var names=new[]{"MainMenu","Chamber01","Chamber02","Chamber03","Chamber04","Chamber05","Chamber06","Finale","Credits"};
            EditorBuildSettings.scenes=names.Select(n=>new EditorBuildSettingsScene(Root+"Scenes/"+n+".unity",true)).ToArray();
            PlayerSettings.companyName="NIS GameJam";PlayerSettings.productName="Laboratory Δ";PlayerSettings.defaultScreenWidth=1920;PlayerSettings.defaultScreenHeight=1080;
            PlayerSettings.fullScreenMode=FullScreenMode.FullScreenWindow;PlayerSettings.colorSpace=ColorSpace.Linear;
            PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Standalone,ScriptingImplementation.Mono2x);AssetDatabase.SaveAssets();
        }
    }
}
