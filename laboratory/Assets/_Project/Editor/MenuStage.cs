using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.Collections.Generic;

namespace Lab.Editor
{
    public sealed partial class Chamber01Builder
    {
        Material StagePaint(string name,string tint,float metal,float smoothness,float emission=0,Texture2D map=null)
        {
            string path=MenuArt+name+".mat";
            var m=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!m)
            {
                m=new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(m,path);
            }
            ColorUtility.TryParseHtmlString("#"+tint,out var color);
            m.SetColor("_BaseColor",color);m.SetFloat("_Metallic",metal);m.SetFloat("_Smoothness",smoothness);
            m.SetTexture("_BaseMap",map);
            if(emission>0)
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor",color.linear*emission);
                m.SetTexture("_EmissionMap",map);
                m.globalIlluminationFlags=MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }
            palette[name]=m;EditorUtility.SetDirty(m);
            return m;
        }

        void MenuStage(LabMenu menu)
        {
            room=new GameObject("Observation bay").transform;
            var g=Obj("Main Camera",room,new(0,2.08f,-3.95f));
            g.tag="MainCamera";
            var camera=g.AddComponent<Camera>();
            camera.fieldOfView=39.5f;
            camera.nearClipPlane=.05f;camera.farClipPlane=50;
            camera.clearFlags=CameraClearFlags.SolidColor;
            camera.backgroundColor=new(.014f,.065f,.09f);
            camera.allowHDR=true;
            var data=camera.GetUniversalAdditionalCameraData();
            data.renderPostProcessing=true;
            data.antialiasing=AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            g.AddComponent<AudioListener>();

            var grain=AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"Art/Chamber01/Abrasion.png");
            StagePaint("Oxide","16242C",.42f,.51f,0,grain);
            StagePaint("Steel","4A606C",.74f,.58f,0,grain);
            StagePaint("Ceramic","E1E8E6",.14f,.44f,0,grain);
            StagePaint("Gasket","0D161C",.16f,.26f,0,grain);
            StagePaint("Wire","CC5616",.17f,.42f,0,grain);
            StagePaint("Cold","8FE7FF",.1f,.65f,3.1f);
            StagePaint("Pilot","FF8438",0,.5f,3.1f);
            StagePaint("Coolant","26BED9",.12f,.66f,1.7f);
            var iris=MenuTexture("Radial",1024,256,(x,y)=>
            {
                float u=x/1023f,v=y/255f;
                float n=.52f*Mathf.PerlinNoise(x*.071f,v*4)+.48f*Mathf.PerlinNoise(x*.73f,v*1.4f);
                float streak=Mathf.Clamp01(.5f+.53f*Mathf.Sin(u*192*Mathf.PI));
                float gradient=Mathf.SmoothStep(.24f,.93f,Mathf.Clamp01(v*2.18f));
                float f=(.29f+n*.92f+.14f*streak)*gradient;
                if(v<.047f || Mathf.Abs(.33f-v)<.008f) f=1;
                return new Color(.10f*f,.89f*f,Mathf.Pow(f,.72f));
            });
            StagePaint("Fiber","FFFFFF",0,.58f,3.55f,iris);
            // Warp a pair of soft rectangular reflections onto the lathed glass.
            var glass=MenuTexture("Reflections",512,128,(x,y)=>
            {
                float a=2*Mathf.PI*x/511, f=3*y/127f;
                float r=f<1?Mathf.Lerp(1,.82f,f):f<2?Mathf.Lerp(.82f,.51f,f-1):Mathf.Lerp(.51f,0,f-2);
                float u=r*Mathf.Cos(a), v=r*Mathf.Sin(a);
                float arc=v+.37f*u*u-.19f*u;
                float band=Mathf.SmoothStep(0,1,Mathf.Clamp01((.082f-Mathf.Abs(arc-.7f))/.057f));
                float soft=Mathf.Exp(-5*(u+.23f)*(u+.23f)-8*(arc-.69f)*(arc-.69f));
                float rim=Mathf.Pow(r,9)*Mathf.Clamp01(-v+.21f);
                return new Color(.018f,.048f,.084f)+new Color(.48f,.84f,1)*(band*soft*.83f+soft*.28f+rim*.49f);
            });
            StagePaint("Lens","FFFFFF",.27f,.91f,1.7f,glass);
            var rail=Installed("ObserverRail",new(1.19f,3.51f,0)).GetComponent<RailObserver>();
            rail.enabled=false;
            rail.pool.enabled=false;
            rail.transform.localScale=Vector3.one*1.475f;
            rail.trolley.localPosition=new(0,-.127f,0);
            rail.pan.localRotation=Quaternion.Euler(0,34,0);
            rail.head.localRotation=Quaternion.Euler(-7,0,0);
            Record(rail,rail.pool,rail.transform,rail.trolley,rail.pan,rail.head);
            foreach(var mesh in rail.GetComponentsInChildren<MeshRenderer>())
            {
                string key=mesh.name switch
                {
                    "Iris"=>"Fiber","Guide" when mesh.transform.parent==rail.head=>"Coolant",
                    "Glass"=>"Lens","Glint"=>"Cold","Reflection"=>"Cold",
                    "Barrel"=>"Gasket","Yoke"=>"Steel","Fork"=>"Steel",
                    _=>null
                };
                if(key==null)continue;
                mesh.sharedMaterial=palette[key];Record(mesh);
            }
            var backdrop=menu.backdrop=room.gameObject.AddComponent<MenuBackdrop>();
            backdrop.observer=rail;backdrop.view=camera;
            MenuOptics(rail);
            SetDressing();
            MenuLight();
        }

        void MenuOptics(RailObserver rail)
        {
            var body=rail.head;
            foreach(int s in new[]{-1,1})
            {
                Drum("Fastener",rail.pan,new(.515f*s,.536f,-.11f),.027f,.018f,"Gasket",true);
                Drum("Fastener head",rail.pan,new(.515f*s,.536f,-.123f),.018f,.012f,"Steel",true);
            }
            for(int i=0;i<12;i++)
            {
                var q=Quaternion.Euler(0,0,i*30+15);
                var stud=q*new Vector3(0,.366f,-.45f);
                Drum("Screw",body,stud,.0081f,.011f,"Steel",true);
                Box("Slot",stud+Vector3.back*.006f,new(.011f,.0024f,.002f),"Gasket",body).transform.localRotation=q;
                var v=q*new Vector3(0,.455f,.018f);
                if(i%2==0)
                {
                    Box("Joint",v,new(.009f,.006f,.193f),"Oxide",body).transform.localRotation=q;
                    Box("Index",q*new Vector3(0,.454f,-.19f),new(.009f,.006f,.116f),"Oxide",body).transform.localRotation=q;
                }
            }
            foreach(int s in new[]{-1,1})
            {
                var arm=Obj("Service cover",rail.pan,new(.543f*s,.307f,0)).transform;
                Box("Hinge",new(.052f*s,.041f,0),new(.037f,.376f,.166f),"Oxide",arm);
                Box("Shell",new(.078f*s,.03f,0),new(.021f,.327f,.127f),"Ceramic",arm);
                Box("Line",new(.09f*s,.12f,0),new(.009f,.029f,.128f),"Wire",arm);
                Box("Indicator",new(0,.157f,-.128f),new(.042f,.012f,.014f),"Pilot",arm);
                for(int i=0;i<6;i++)
                    Box("Exhaust",new(.092f*s,i*.019f-.075f,0),new(.008f,.008f,.089f),"Steel",arm);
                // Strain relief for the moving lens motor. All points move with the yoke.
                Cable(rail.pan,"Loom"+s,new(.56f*s,.034f,.1f),new(.78f*s,.13f,.41f),
                    new(.69f*s,.63f,.39f),new(.19f*s,.56f,.059f),.028f,"Gasket");
                Cable(rail.pan,"Power"+s,new(.56f*s,.003f,.139f),new(.69f*s,.16f,.54f),
                    new(.54f*s,.55f,.49f),new(.12f*s,.52f,.094f),.012f,"Wire");
            }
        }

        void Cable(Transform parent,string name,Vector3 a,Vector3 b,Vector3 c,Vector3 d,float r,string mat)
        {
            int steps=26,sides=10;
            var points=new List<Vector3>();
            var coords=new List<Vector2>();
            var faces=new List<int>();
            Vector3 right=Vector3.right;
            for(int i=0;i<=steps;i++)
            {
                float t=i/(float)steps,u=1-t;
                var p=u*u*u*a+3*u*u*t*b+3*t*t*u*c+t*t*t*d;
                var tangent=(u*u*(b-a)+2*u*t*(c-b)+t*t*(d-c)).normalized;
                right=Vector3.ProjectOnPlane(right,tangent).normalized;
                var up=Vector3.Cross(tangent,right);
                for(int j=0;j<sides;j++)
                {
                    float f=(float)j/sides,q=2*Mathf.PI*f;
                    points.Add(p+r*(Mathf.Cos(q)*right+Mathf.Sin(q)*up));
                    coords.Add(new(f,t));
                    if(i==steps)continue;
                    int h=i*sides+j,k=i*sides+(j+1)%sides;
                    faces.AddRange(new[]{h,k,h+sides,k,k+sides,h+sides});
                }
            }
            string path=MenuArt+name+".asset";
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(!mesh){mesh=new Mesh{name=name};AssetDatabase.CreateAsset(mesh,path);}
            mesh.Clear();mesh.SetVertices(points);mesh.SetTriangles(faces,0);mesh.SetUVs(0,coords);
            mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();
            EditorUtility.SetDirty(mesh);
            var tube=Obj(name,parent,Vector3.zero);
            tube.AddComponent<MeshFilter>().sharedMesh=mesh;
            tube.AddComponent<MeshRenderer>().sharedMaterial=palette[mat];
        }

        void SetDressing()
        {
            var gallery=Obj("Circulation",room,new(0,0,6.4f)).transform;
            gallery.localRotation=Quaternion.Euler(0,16,0);
            for(int i=-4;i<=5;i++)
            {
                float x=i*2.12f;
                Box("Wall",new(x,2,2.12f),new(2.1f,12,.4f),"Steel",gallery);
                Box("Recess",new(x,1,1.83f),new(1.78f,7,.24f),"Oxide",gallery);
                Box("Column",new(x-.89f,2,1.49f),new(.18f,12,.7f),"Gasket",gallery);
                Box("Flange",new(x-.89f,2,1.17f),new(.34f,12,.085f),"Steel",gallery);
                Box("Inspection strip",new(x-.89f,2.97f,1.11f),new(.064f,3.1f,.075f),"Coolant",gallery);
                for(int k=0;k<3;k++)
                    Drum("Feed",gallery,new(x-.47f+k*.43f,.7f,1.5f),.168f,9,k==1?"Steel":"Oxide");
                Box("Overhead brace",new(x,5.25f,0),new(.29f,.28f,7.8f),"Steel",gallery);
                Box("Strip",new(x,5.08f,.32f),new(.096f,.04f,4.4f),"Cold",gallery);
                Box("Railing",new(x,.26f,-1.19f),new(.064f,1.36f,.075f),"Oxide",gallery);
                Box("Marker",new(x,-.53f,-1.27f),new(.17f,.05f,.04f),i%3==0?"Pilot":"Cold",gallery);
            }
            Box("Walkway",new(0,-.51f,.28f),new(22,.34f,3.01f),"Oxide",gallery);
            foreach(float y in new[]{.19f,.88f})Box("Handrail",new(0,y,-1.19f),new(22,.064f,.063f),"Oxide",gallery);
            Box("Underside",new(0,-.72f,-1.15f),new(22,.07f,.13f),"Coolant",gallery);
            for(int i=0;i<4;i++)
            {
                Box("Chain",new(-.22f-i*.18f,3.77f,2+i*.49f),new(.04f,6,.046f),"Oxide",room);
                Box("Console",new(3.39f+i*.3f,.27f,1.09f),new(.22f,1.3f,.63f),"Steel",room);
                Box("Fuse",new(3.39f+i*.3f,.73f,.74f),new(.12f,.044f,.024f),"Pilot",room);
            }
            foreach(var p in new[]{new Vector3(.08f,1.88f,-.96f),new Vector3(2.52f,1.7f,-.83f),new Vector3(.62f,2.1f,1)})
            {
                var dust=Fx("Dust",room,p);
                var shape=dust.shape;shape.radius=1.1f;
                var main=dust.main;main.prewarm=true;main.startSize=new ParticleSystem.MinMaxCurve(.0015f,.0054f);
                main.startSpeed=.048f;main.startLifetime=11;
                main.startColor=new Color(.64f,.89f,.98f,.3f);
                Record(dust);
            }
        }

        void MenuLight()
        {
            RenderSettings.ambientMode=AmbientMode.Flat;
            RenderSettings.ambientLight=new Color(.18f,.24f,.27f);
            RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;
            RenderSettings.fogColor=new Color(.032f,.116f,.16f);RenderSettings.fogDensity=.082f;
            var key=Glow(new(-.12f,3.62f,-1.32f),"Cold",4.7f,5);
            key.color=new(.83f,.945f,1);
            Glow(new(2.4f,2.76f,1.01f),"Coolant",8,5);
            Glow(new(.64f,1.48f,-1.64f),"Coolant",.79f,2.5f);
            Glow(new(.57f,3.1f,4.79f),"Cold",25,8);
            Glow(new(4.5f,1.02f,4.7f),"Coolant",19,8);
            Glow(new(3.25f,.67f,.26f),"Pilot",2.65f,3.8f);
            string path=MenuArt+"Optics.asset";
            var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if(!profile){profile=ScriptableObject.CreateInstance<VolumeProfile>();AssetDatabase.CreateAsset(profile,path);}
            T Apply<T>() where T:VolumeComponent
            {
                if(!profile.TryGet<T>(out var effect))
                {
                    effect=profile.Add<T>();AssetDatabase.AddObjectToAsset(effect,profile);
                }
                EditorUtility.SetDirty(effect);
                return effect;
            }
            var dof=Apply<DepthOfField>();
            dof.mode.Override(DepthOfFieldMode.Gaussian);
            dof.gaussianStart.Override(4.72f);dof.gaussianEnd.Override(8.1f);
            dof.gaussianMaxRadius.Override(1.45f);dof.highQualitySampling.Override(true);
            var bloom=Apply<Bloom>();
            bloom.threshold.Override(1.05f);bloom.intensity.Override(.57f);
            Apply<FilmGrain>().intensity.Override(.18f);
            Apply<Vignette>().intensity.Override(.29f);
            Apply<Tonemapping>().mode.Override(TonemappingMode.ACES);
            var volume=room.gameObject.AddComponent<Volume>();
            volume.isGlobal=true;volume.sharedProfile=profile;
            EditorUtility.SetDirty(profile);
        }
    }
}
