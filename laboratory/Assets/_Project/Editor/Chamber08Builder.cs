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
        [MenuItem("Lab/Build Chamber08")] public static void Build08()=>new Chamber01Builder().Room08();
        void Room08()
        {
            Begin(8,"ВЫХОД","","",5,6,6,new(0,.05f,-4));
            var f=Trigger("Seal",new(0,1,1.75f),new(10,3,6)).AddComponent<FinalSequence>();
            f.player=player;f.entrance=Place(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Prefabs/Door.prefab"),new(0,0,-5.3f)).GetComponent<Door>();
            var window=ModelAt("Finale/FakeWindow",new(0,.2f,5.52f));
            window.transform.localScale=new(1.68f,1.38f,1);
            Texture2D Picture(bool snow){
                string path=Root+"Materials/"+(snow?"Static":"Daylight")+".asset";
                var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(path);if(tex)return tex;
                tex=new Texture2D(320,160);var random=new System.Random(7);
                for(int x=0;x<320;x++)for(int y=0;y<160;y++){
                    float dx=x-160,dy=y-55;
                    Color c=Color.Lerp(new(1,.86f,.55f),new(.18f,.61f,.93f),dy/105);
                    if(dy<0)c=Mathf.Abs(dx)<-dy*1.84f?new(.39f,.46f,.54f):new(.71f,.78f,.32f);
                    if(dy<0&&Mathf.Abs(dx)<2&&y%20<10)c=Color.white;
                    if((dx-32)*(dx-32)+(dy-49)*(dy-49)<120)c=new(1,.97f,.78f);
                    foreach(int side in new[]{-1,1})for(int j=1;j<=5;j++){
                        float u=side*dx-j*j*5-13,v=dy+j*j*1.65f;
                        if(v>0&&v<j*14&&Mathf.Abs(u)<j)c=new(.25f,.22f,.13f);
                        if(u*u+(v-j*14)*(v-j*14)<j*j*64)c=Color.Lerp(new(.16f,.41f,.26f),new(.72f,.84f,.28f),.4f+v/(j*12)-1);}
                    tex.SetPixel(x,y,snow?Color.white*(float)random.NextDouble():c);}
                tex.Apply();AssetDatabase.CreateAsset(tex,path);return tex;}
            var day=Mat("Street","FFFFFF");day.shader=Shader.Find("Universal Render Pipeline/Unlit");
            var street=AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"Art/Textures/Street.png");
            day.mainTexture=street?street:Picture(false);
            f.noise=Mat("Noise","FFFFFF");f.noise.shader=day.shader;f.noise.mainTexture=Picture(true);
            var original=Find(window,"Screen").GetComponent<Renderer>();original.sharedMaterial=day;Record(original);
            var quad=GameObject.CreatePrimitive(PrimitiveType.Quad);quad.name="Screen UV";quad.transform.SetParent(room);
            quad.transform.position=new(0,2.96f,5.38f);quad.transform.localScale=new(6.63f,3.24f,1);
            f.screen=quad.GetComponent<Renderer>();f.screen.sharedMaterial=day;
            f.sun=Glow(new(0,3,3.8f),"Gold",18,11);f.sun.color=new(1,.74f,.4f);
            ModelAt("Finale/Projector",new(0,5.9f,.4f));
            f.projection=Obj("Projection",room,new(0,5.49f,.69f));
            f.projection.transform.LookAt(quad.transform);
            var spot=f.projection.AddComponent<Light>();spot.type=LightType.Spot;spot.spotAngle=68;spot.range=9;spot.intensity=30;
            var cone=Obj("Beam",f.projection.transform,Vector3.zero).AddComponent<MeshFilter>();
            string meshPath=Root+"Materials/Frustum.asset";var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
            if(!mesh){mesh=new Mesh();mesh.vertices=new[]{Vector3.zero,new Vector3(-3,-1.6f,5),new Vector3(-3,1.6f,5),new Vector3(3,1.6f,5),new Vector3(3,-1.6f,5)};
                mesh.triangles=new[]{0,2,1,0,3,2,0,4,3,0,1,4};mesh.RecalculateNormals();AssetDatabase.CreateAsset(mesh,meshPath);}
            cone.sharedMesh=mesh;var mist=Mat("Mist","FFFFFF");mist.CopyPropertiesFromMaterial(palette["Glass"]);mist.color=new(.76f,.91f,1,.16f);mist.SetFloat("_Cull",0);
            cone.gameObject.AddComponent<MeshRenderer>().sharedMaterial=mist;
            Fx("Dust",f.projection.transform,new(0,0,3));f.projection.SetActive(false);
            f.gas=new ParticleSystem[3];
            var vapor=Mat("Vapor","FFFFFF");vapor.CopyPropertiesFromMaterial(mist);vapor.color=new(.45f,.57f,.46f,.062f);
            for(int j=0;j<3;j++){
                var pos=new Vector3((j-1)*3,.7f,5.27f);
                ModelAt("Finale/GasVent",pos,180);
                var ps=Obj("Gas",room,pos).AddComponent<ParticleSystem>();f.gas[j]=ps;ps.Stop();
                ps.transform.Rotate(195,0,0);var main=ps.main;main.playOnAwake=false;main.startLifetime=5;main.startSize=new ParticleSystem.MinMaxCurve(.3f,1.4f);main.startSpeed=1.45f;
                var rate=ps.emission;rate.rateOverTime=40;var sh=ps.shape;sh.radius=.12f;sh.angle=27;
                ps.GetComponent<ParticleSystemRenderer>().sharedMaterial=vapor;}
            f.blur=Obj("Blackout",room,Vector3.zero).AddComponent<Volume>();f.blur.isGlobal=true;f.blur.weight=0;f.blur.priority=10;
            var path=Root+"Settings/Final.asset";var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if(!profile){
                profile=ScriptableObject.CreateInstance<VolumeProfile>();AssetDatabase.CreateAsset(profile,path);
                var v=profile.Add<UnityEngine.Rendering.Universal.Vignette>(true);v.intensity.value=.68f;AssetDatabase.AddObjectToAsset(v,profile);
                var dof=profile.Add<UnityEngine.Rendering.Universal.DepthOfField>(true);dof.mode.value=UnityEngine.Rendering.Universal.DepthOfFieldMode.Gaussian;
                dof.gaussianStart.value=.1f;dof.gaussianEnd.value=1;dof.gaussianMaxRadius.value=1.5f;AssetDatabase.AddObjectToAsset(dof,profile);EditorUtility.SetDirty(profile);}
            f.blur.sharedProfile=profile;
            End();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);sceneName="Credits";
            var camera=new GameObject("Credits camera",typeof(Camera)).GetComponent<Camera>();camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.black;
            var canvas=Rect("Credits",null,Vector2.zero,.5f);
            canvas.gameObject.AddComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
            var scale=canvas.gameObject.AddComponent<UnityEngine.UI.CanvasScaler>();scale.uiScaleMode=UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;scale.referenceResolution=new(1920,1080);
            var roll=canvas.gameObject.AddComponent<Credits>().roll=Rect("Roll",canvas,new(1200,640),.5f);
            UI(roll,"Logo",new(1100,155),.83f,bold,105,"Laboratory <color=#40DAFF>Δ</color>");
            UI(roll,"Team",new(1100,120),.51f,semi,44,"Команда Laboratory Δ    /    NIS GameJam 2026");
            UI(roll,"Tools",new(1100,120),.24f,mono,31,"Unity    Blender    Codex    Claude    ElevenLabs");
            End();
        }
    }
}
