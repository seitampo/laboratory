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
        LabMenu Interface(bool pause){
            var root=Rect(pause?"PauseMenu":"Navigation",null,Vector2.zero,.5f);
            var canvas=root.gameObject.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=92;
            var scaler=root.gameObject.AddComponent<UnityEngine.UI.CanvasScaler>();scaler.uiScaleMode=UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new(1920,1080);scaler.matchWidthOrHeight=1;
            root.gameObject.AddComponent<UnityEngine.UI.GraphicRaycaster>();
            var m=root.gameObject.AddComponent<LabMenu>();m.mixer=AssetDatabase.LoadAssetAtPath<UnityEngine.Audio.AudioMixer>(Root+"Audio/Main.mixer");
            
            if(!pause){
                var scrim=Rect("Shade",root,Vector2.zero,.5f);
                scrim.anchorMin=Vector2.zero;scrim.anchorMax=Vector2.one;
                var shade=scrim.gameObject.AddComponent<UnityEngine.UI.RawImage>();
                var path=Root+"Materials/MenuShade.asset";
                var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                if(!tex){
                    tex=new Texture2D(256,1,TextureFormat.RGBA32,false);tex.wrapMode=TextureWrapMode.Clamp;
                    for(int i=0;i<256;i++)tex.SetPixel(i,0,new Color(.016f,.046f,.075f,Mathf.Lerp(.99f,0,Mathf.SmoothStep(0,1,i/165f))));
                    tex.Apply();AssetDatabase.CreateAsset(tex,path);}
                shade.texture=tex;shade.raycastTarget=false;
            }
            var panel=Rect("Navigation",root,new(670,950),.5f);m.panel=panel.gameObject;
            if(!pause){
                panel.anchorMin=panel.anchorMax=new(0,.5f);panel.pivot=new(0,.5f);panel.anchoredPosition=new(110,0);
            }else panel.gameObject.AddComponent<UnityEngine.UI.Image>().color=new(.008f,.021f,.038f,.96f);
            var cyan=new Color(.19f,.85f,.98f);
            TMPro.TMP_Text Type(string name,string value,int size,float y,TMPro.TMP_FontAsset face,Color color){
                var t=UI(panel,name,new(598,112),y,face,size,value);t.alignment=TMPro.TextAlignmentOptions.MidlineLeft;
                t.color=color;t.textWrappingMode=TMPro.TextWrappingModes.NoWrap;return t;}
            Type("Index",pause?"Δ    /    СИСТЕМА":"N I S     /     G A M E   J A M      2 0 2 6",17,.913f,mono,cyan);
            m.heading=Type("Title","LABORATORY",78,.808f,bold,Color.white);
            var stripe=Rect("Separator",panel,new(596,2),.728f);
            stripe.gameObject.AddComponent<UnityEngine.UI.Image>().color=new(.38f,.83f,.95f,.38f);
            m.rows=new UnityEngine.UI.Button[7];m.labels=new TMPro.TMP_Text[7];
            for(int i=0;i<7;i++){
                var row=Rect("Command "+i,panel,new(590,69),.648f-i*.085f);
                var img=row.gameObject.AddComponent<UnityEngine.UI.Image>();
                var button=m.rows[i]=row.gameObject.AddComponent<UnityEngine.UI.Button>();button.targetGraphic=img;
                var c=button.colors;c.normalColor=new(.05f,.13f,.18f,.3f);c.highlightedColor=new(.036f,.36f,.465f,.85f);c.selectedColor=c.normalColor;
                c.disabledColor=new(.04f,.08f,.12f,.2f);c.pressedColor=new(.075f,.48f,.56f);c.fadeDuration=.16f;button.colors=c;
                var text=m.labels[i]=UI(row,"Action",new(459,62),.5f,semi,32);text.alignment=TMPro.TextAlignmentOptions.Left;
                var num=UI(row,"Index",new(44,48),.5f,mono,16,(i+1).ToString("00"));num.rectTransform.anchoredPosition=new(-258,0);num.color=cyan;
                var arrow=UI(row,"More",new(46,60),.5f,mono,24,"→");arrow.rectTransform.anchoredPosition=new(252,0);arrow.color=cyan;
                var dash=Rect("Edge",row,new(3,68),.5f);dash.anchoredPosition=new(-294,0);
                dash.gameObject.AddComponent<UnityEngine.UI.Image>().color=i==0?cyan:new(.24f,.58f,.68f,.32f);
            }
            if(!pause)Type("Build","Δ     /     ОБЪЕКТ   01                       СЕКТОР   А",16,.049f,mono,new(.54f,.69f,.74f));
            return m;
        }
        void MenuRoom(){
            if(SceneManager.GetActiveScene().isDirty)throw new System.Exception("Save first");
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            Materials();Style();Folder("Resources");
            var pause=Interface(true);pause.panel.SetActive(false);
            PrefabUtility.SaveAsPrefabAsset(pause.gameObject,Root+"Resources/PauseMenu.prefab");Object.DestroyImmediate(pause.gameObject);
            var m=Interface(false);m.Show(0);m.rows[1].interactable=false;m.labels[1].color=new(.43f,.52f,.6f);
            room=new GameObject("Atrium").transform;
            var cam=Obj("Main Camera",room,new(0,2.1f,-5));cam.tag="MainCamera";
            var lens=cam.AddComponent<Camera>();lens.fieldOfView=42;lens.clearFlags=CameraClearFlags.SolidColor;lens.backgroundColor=new(.01f,.026f,.042f);
            UnityEngine.Rendering.Universal.UniversalAdditionalCameraData data=cam.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
            data.renderPostProcessing=true;
            cam.AddComponent<AudioListener>();m.fly=cam.transform;
            Mat("Obsidian","0B1720",.54f);Mat("Enamel","CBDADE",.26f);
            var optic=Mat("Optic","00CCFF",.12f,2.1f);
            optic.shader=Shader.Find("Universal Render Pipeline/Unlit");optic.SetColor("_BaseColor",new Color(.02f,2.4f,5.2f));Mat("Iris","036488",.62f,.28f);
            Mat("Backlight","29BCD7",.2f,.75f);
            var focus=m.iris=Obj("Sentinel",room,new(1.54f,2.16f,-.34f)).transform;
            focus.localRotation=Quaternion.Euler(-7,23,-9);
            void Disc(string name,float z,float r,float length,string color){
                Drum(name,focus,new(0,0,z),r,length,color,true);}
            Disc("Rotor",.32f,.78f,1.12f,"Steel");
            Disc("Rear trim",.61f,.844f,.13f,"Enamel");
            Disc("Seal",.48f,.87f,.12f,"Obsidian");
            Disc("Ceramic casing",.096f,.934f,.67f,"Enamel");
            Disc("Inner frame",-.199f,.944f,.077f,"Dark");
            Disc("Face",-.282f,.924f,.106f,"Enamel");
            Disc("Graphite bezel",-.35f,.75f,.16f,"Obsidian");
            Disc("Silver chamfer",-.423f,.652f,.064f,"Steel");
            Disc("Seal",-.46f,.61f,.087f,"Ink");
            Disc("Aperture",-.506f,.506f,.038f,"Optic");
            Disc("Retaining ring",-.53f,.473f,.066f,"Obsidian");
            Disc("Glass",-.564f,.423f,.042f,"Iris");
            Disc("Light",-.591f,.36f,.045f,"Optic");
            Disc("Inner bezel",-.625f,.278f,.046f,"Ink");
            Disc("Pupil",-.65f,.241f,.049f,"Obsidian");
            Disc("Core",-.679f,.101f,.017f,"Optic");
            Disc("Inner light",-.69f,.064f,.016f,"Iris");
            Drum("Catchlight",focus,new(-.093f,.125f,-.688f),.043f,.022f,"Optic",true);
            Drum("Catchlight small",focus,new(-.153f,.081f,-.69f),.014f,.013f,"Optic",true);
            var ticks=m.rotor=Obj("Encoder",focus,Vector3.zero).transform;
            for(int i=0;i<60;i++){
                var q=Quaternion.Euler(0,0,6*i);
                Box("Index",q*new Vector3(0,.552f,-.511f),new(.013f,i%5==0?.063f:.022f,.015f),i%5==0?"Lamp":"Steel",ticks).transform.localRotation=q;
                if(i%5==0){
                    var pt=q*Vector3.up*.839f;
                    Drum("Bolt",focus,pt-Vector3.forward*.335f,.031f,.038f,"Dark",true);
                    Box("Joint",q*new Vector3(0,.84f,-.342f),new(.011f,.176f,.015f),"Dark",focus).transform.localRotation=q*Quaternion.Euler(0,0,0);
                }
                Box("Vent",q*Vector3.up*.938f+Vector3.forward*.322f,new(.043f,.023f,.15f),"Dark",focus).transform.localRotation=q;}
            foreach(int i in new[]{-1,1}){
                var g=Drum("Gimbal pivot",focus,new(i*.99f,0,.24f),.25f,.29f,"Steel");g.transform.Rotate(0,0,90);
                Box("Bracket",new(i*1.14f,.68f,.26f),new(.19f,1.58f,.31f),"Dark",focus);
                Box("Vertical stripe",new(i*1.14f,.77f,.091f),new(.036f,1,.023f),"Backlight",focus);}
            Box("Mount",new(1.77f,3.67f,-.17f),new(2.87f,.32f,.79f),"Steel",room);
            Drum("Bearing",room,new(1.77f,4.24f,-.17f),.36f,1.19f,"Dark");
            for(int i=-7;i<=9;i+=2){
                Piece("FloorGrate_2x2",new(i,-1,3));
                for(int j=0;j<3;j++)Kit("Wall_2x3_Plain",new(i,-1+j*3,6),0,"Panel");
                Piece("Railing_2m",new(i,.28f,3.42f));}
            for(int x=-6;x<=8;x+=2){
                Drum("Hydraulic",room,new(x+.42f,-1.36f,4.1f),.21f,3.1f,"Steel");
                Box("Bracket",new(x,-.55f,3.4f),new(.14f,2.1f,.21f),"Steel",room).transform.Rotate(0,0,42);}
            Box("Service bridge",new(0,.12f,3.66f),new(12,.32f,2),"Dark",room);
            Box("Bridge edge",new(0,.1f,2.64f),new(12,.036f,.026f),"Backlight",room);
            for(int i=-2;i<=3;i++){
                float x=i*2;
                Box("Rib",new(x,2,5),new(.24f,8,.48f),"Dark",room);
                Box("Slit",new(x,3,4.74f),new(.054f,4.3f,.04f),"Backlight",room);
                Box("Beam",new(x,4.9f,1),new(.32f,.37f,9),"Dark",room);}
            Box("Top rail",new(0,4.45f,2),new(15,.28f,.34f),"Steel",room);
            Box("Light",new(0,4.24f,2),new(15,.055f,.21f),"Lamp",room);
            Glow(new(.27f,3.47f,-2.17f),"Lamp",5.4f,5);
            Glow(new(2.92f,1.2f,.3f),"CyanGlow",7,5);
            Glow(new(1,1.5f,3),"Backlight",1.2f,5);
            Fx("Dust",room,new(1.8f,2,-1.5f));
            RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new(.18f,.24f,.33f);
            RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogColor=new(.033f,.083f,.13f);RenderSettings.fogDensity=.068f;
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
