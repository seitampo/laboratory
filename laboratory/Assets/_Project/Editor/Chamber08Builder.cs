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
            var f=Trigger("Seal",new(0,1,3.95f),new(10,5,4.42f)).AddComponent<FinalSequence>();
            f.player=player;f.entrance=Place(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Prefabs/Door.prefab"),new(0,0,-5.3f)).GetComponent<Door>();
            foreach(Transform child in room)
                if(child.name.Contains("Lamp"))child.gameObject.SetActive(false);
            RenderSettings.ambientLight=new(.57f,.53f,.46f);
            RenderSettings.fogDensity=.008f;
            f.key=room.Find("Cold key").GetComponent<Light>();
            f.key.transform.rotation=Quaternion.Euler(27,151,0);
            f.key.color=new(1,.82f,.58f);f.key.intensity=1.45f;
            f.observer=Installed("ObserverRail",new(.64f,5.9f,3.52f)).GetComponent<RailObserver>();
            f.observer.target=player.view;f.observer.pool.enabled=false;Record(f.observer,f.observer.pool);
            f.iris=Mat("LastIris","FFFFFF");
            f.iris.shader=Shader.Find("Universal Render Pipeline/Unlit");
            f.iris.SetColor("_BaseColor",new Color(.07f,1.63f,2.4f));
            f.iris.mainTexture=MenuTexture("Iridescence",512,128,(x,y)=>{
                float radius=y/127f;
                float a=x*2*Mathf.PI/511;
                float striation=.79f+.11f*Mathf.Cos(a*93)+.1f*Mathf.Cos(a*62);
                float rim=Mathf.Exp(-280*(radius-.36f)*(radius-.36f));
                float tint=.19f+.77f*rim+.29f*Mathf.Max(Mathf.Sin(a),0);
                return Color.white*tint*striation;
            });
            var lightPool=Mat("Afternoon","FFFFFF");
            lightPool.CopyPropertiesFromMaterial(palette["Glass"]);
            lightPool.shader=Shader.Find("Universal Render Pipeline/Unlit");
            lightPool.SetFloat("_Surface",1);lightPool.SetFloat("_ZWrite",0);
            lightPool.SetFloat("_SrcBlend",(float)BlendMode.SrcAlpha);
            lightPool.SetFloat("_DstBlend",(float)BlendMode.One);
            lightPool.renderQueue=3000;
            lightPool.color=new(1,.79f,.48f,.24f);
            lightPool.mainTexture=MenuTexture("Afternoon",768,512,(x,y)=>{
                float t=y/511f,u=x/767f+.31f*t-.255f;
                float edge=Mathf.Min(Mathf.Min(t,1-t),Mathf.Min(u,1-u));
                float distance=Mathf.Min(Mathf.Abs(u-.166f),Mathf.Abs(u-.834f));
                float mask=Mathf.SmoothStep(0,1,(distance-.004f)*58)*Mathf.SmoothStep(0,1,edge*48);
                float leaves=Mathf.PerlinNoise(x*.015f,y*.039f)+.27f*Mathf.PerlinNoise(x*.072f,y*.082f);
                return new Color(1,1,1,mask*(.12f+.88f*Mathf.SmoothStep(0,1,(leaves-.26f)*1.8f)));
            });
            f.sunbeam=Print(room,"Dappled light",new(0,.024f,1.34f),new(9.54f,6.52f),new(90,0,0),lightPool).gameObject;
            Glow(new(-3.22f,1.88f,-.92f),"Lamp",2.5f,3).color=new(1,.86f,.65f);
            f.piston=Box("Telescopic shaft",new(0,-.24f,0),new(.214f,.12f,.212f),"Steel",f.observer.trolley).transform;
            var day=Mat("Afterlight","FFFFFF");
            day.shader=Shader.Find("Laboratory/Afterlight");
            day.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"Art/Street.png");
            if(!day.mainTexture)throw new System.Exception("Street texture missing");
            f.screen=Print(room,"Courtyard",new(0,2.44f,5.29f),new(8.44f,3.84f),Vector3.zero,day).GetComponent<Renderer>();
            var concrete=Box("Sealed slab",new(0,2.44f,5.54f),new(8.62f,3.94f,.27f),"WallPanel",room,true);
            concrete.GetComponent<Renderer>().sharedMaterial=Ink("Used_WallPanel");
            var rng=new System.Random(44);
            float Rand()=> (float)rng.NextDouble();
            for(int row=0;row<4;row++)
            for(int col=0;col<10;col++){
                if(Rand()<.18f)continue;
                float x=-2.23f+col*.476f+Rand()*.09f,y=1.07f+row*.378f+Rand()*.12f;
                for(int j=0;j<5;j++){
                    var cut=Box("Score",new(x+j*.062f,y+Rand()*.034f,5.39f-j*.0006f),
                        new(.008f+Rand()*.006f,j==4?.384f:.22f+Rand()*.08f,.002f),"Steel",room);
                    if(j==4)cut.transform.position+=Vector3.left*.15f;
                    cut.transform.rotation=Quaternion.Euler(0,0,(j==4?-53:0)+Rand()*14-7);
                }
            }
            Mat("AshWood","AA7646");Mat("Sage","547554");
            foreach(int sign in new[]{-1,1}){
                Box("Reveal",new(sign*4.3f,2.44f,5.35f),new(.18f,4.12f,.44f),"Steel",room);
                Box("Lintel",new(0,2.44f+sign*1.98f,5.35f),new(8.48f,.14f,.42f),"Dark",room);
                Box("Mullion",new(sign*2.83f,2.44f,5.23f),new(.055f,3.87f,.09f),"Steel",room);
                Box("Entry lining",new(sign*3.37f,2.02f,-5.39f),new(3.28f,4.04f,.36f),"WallPanel",room,true);
                Box("Seat support",new(-3.93f,.2f,-.84f+sign*1.16f),new(.56f,.41f,.09f),"Dark",room,true);
                Box("Skirting",new(sign*4.78f,.21f,0),new(.18f,.42f,10.56f),"Steel",room);
            }
            Box("Entry header",new(0,3.62f,-5.39f),new(3.48f,.83f,.36f),"WallPanel",room);
            Box("Window sill",new(0,.39f,5.15f),new(8.86f,.15f,.72f),"Slab",room,true);
            Box("Seat",new(-3.93f,.41f,-.84f),new(.69f,.09f,2.88f),"Steel",room,true);
            for(int j=0;j<7;j++)
                Box("Ash slat",new(j<4?-4.17f+.16f*j:-4.24f,j<4?.48f:.68f+(j-4)*.16f,-.84f),
                    j<4?new(.145f,.065f,2.94f):new(.07f,.128f,2.94f),"AshWood",room);
            foreach(int side in new[]{-1,1}){
                var p=new Vector3(side*3.91f,0,side>0?3.77f:2.94f);
                Box("Planter",p+Vector3.up*.36f,new(.68f,.72f,.68f),"Slab",room,true);
                Box("Soil",p+Vector3.up*.72f,new(.61f,.025f,.61f),"Dark",room);
                for(int j=0;j<24;j++){
                    var leaf=GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    Object.DestroyImmediate(leaf.GetComponent<Collider>());
                    leaf.name="Leaf";leaf.transform.SetParent(room);
                    float length=.53f+Rand()*.85f;
                    leaf.transform.rotation=Quaternion.Euler(0,j*137,0)*Quaternion.Euler(10+Rand()*54,0,0);
                    leaf.transform.position=p+Vector3.up*.69f+leaf.transform.up*(length*.46f);
                    leaf.transform.localScale=new(.136f,length,.034f);
                    leaf.GetComponent<Renderer>().sharedMaterial=palette["Sage"];
                }
            }
            f.sun=Glow(new(-1,3.2f,4.65f),"Gold",25,11);f.sun.color=new(1,.8f,.51f);
            Fx("Dust",room,new(-1,2.52f,2.11f));
            ModelAt("Finale/Projector",new(0,5.9f,.4f));
            f.projection=Obj("Projection",room,new(0,5.49f,.69f));
            f.projection.transform.LookAt(f.screen.transform);
            var spot=f.projection.AddComponent<Light>();spot.type=LightType.Spot;spot.spotAngle=68;spot.range=9;spot.intensity=12;
            var cone=Obj("Beam",f.projection.transform,Vector3.zero).AddComponent<MeshFilter>();
            string meshPath=Root+"Materials/Frustum.asset";var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
            if(!mesh){mesh=new Mesh();mesh.vertices=new[]{Vector3.zero,new Vector3(-3,-1.6f,5),new Vector3(-3,1.6f,5),new Vector3(3,1.6f,5),new Vector3(3,-1.6f,5)};
                mesh.triangles=new[]{0,2,1,0,3,2,0,4,3,0,1,4};mesh.RecalculateNormals();AssetDatabase.CreateAsset(mesh,meshPath);}
            cone.sharedMesh=mesh;var mist=Mat("Mist","FFFFFF");mist.CopyPropertiesFromMaterial(palette["Glass"]);mist.color=new(.76f,.91f,1,.065f);mist.SetFloat("_Cull",0);
            cone.gameObject.AddComponent<MeshRenderer>().sharedMaterial=mist;
            Fx("Dust",f.projection.transform,new(0,0,3));f.projection.SetActive(false);
            f.gas=new ParticleSystem[3];
            var vapor=Mat("Vapor","FFFFFF");vapor.CopyPropertiesFromMaterial(mist);
            vapor.shader=Shader.Find("Universal Render Pipeline/Unlit");
            vapor.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            vapor.color=new(.72f,.79f,.8f,.26f);
            vapor.SetFloat("_BlendModePreserveSpecular",0);
            vapor.SetFloat("_SrcBlend",(float)BlendMode.SrcAlpha);
            vapor.SetShaderPassEnabled("ShadowCaster",false);
            vapor.mainTexture=MenuTexture("Condensation",128,128,(x,y)=>{
                float v=Mathf.Clamp01(1-new Vector2(x-64,y-64).magnitude/63);
                return new Color(1,1,1,v*v*(.34f+Mathf.PerlinNoise(x*.09f,y*.09f)));});
            for(int j=0;j<3;j++){
                var pos=new Vector3(j==0?-4.57f:4.57f,.64f,j==2?3.5f:-3.28f);
                ModelAt("Finale/GasVent",pos,j==0?90:-90);
                var ps=Obj("Gas",room,pos).AddComponent<ParticleSystem>();f.gas[j]=ps;ps.Stop();
                ps.transform.Rotate(-9,j==0?90:-90,0);var main=ps.main;main.playOnAwake=false;main.cullingMode=ParticleSystemCullingMode.AlwaysSimulate;main.startLifetime=5;main.startSize=new ParticleSystem.MinMaxCurve(.56f,1.5f);main.startSpeed=1.24f;
                var rate=ps.emission;rate.rateOverTime=40;var sh=ps.shape;sh.radius=.12f;sh.angle=27;
                var particles=ps.GetComponent<ParticleSystemRenderer>();
                particles.sharedMaterial=vapor;particles.shadowCastingMode=ShadowCastingMode.Off;
                var rise=ps.sizeOverLifetime;rise.enabled=true;
                rise.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.Linear(0,.25f,1,2.1f));}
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
            var logo=Rect("Wordmark",canvas,new(900,81),.5f).gameObject.AddComponent<UnityEngine.UI.RawImage>();
            logo.texture=LaboratoryMark();canvas.GetComponent<Credits>().logo=logo;
            UI(roll,"Team",new(1100,120),.51f,semi,44,"Команда Laboratory Δ    /    NIS GameJam 2026");
            UI(roll,"Tools",new(1100,120),.24f,mono,31,"Unity    Blender    Codex    Claude    ElevenLabs");
            End();
        }
    }
}
