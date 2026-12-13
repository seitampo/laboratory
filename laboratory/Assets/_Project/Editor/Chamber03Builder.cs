using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Linq;
namespace Lab.Editor
{
    public sealed partial class Chamber01Builder
    {
        SurfaceDetector run;
        [MenuItem("Lab/Build Chamber03")] public static void Build03()=>new Chamber01Builder().Room03();
        void Room03()
        {
            if(SceneManager.GetActiveScene().isDirty||Application.isPlaying)throw new System.Exception("Save changes first");
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            sceneName="Chamber03";number=3;
            Materials();Style();
            foreach(string key in new[]{"Floor","WallPanel","Steel","Dark","Naval","Amber"})palette[key]=Ink("Used_"+key);
            palette["Gold"]=AssetDatabase.LoadAssetAtPath<Material>(Root+"Materials/M_Gold.mat");
            Mat("Frost03","D6F2FA",.06f,.24f);
            Mat("Syrup03","C7640E",.18f,.24f).SetFloat("_Smoothness",.92f);
            Mat("Honey03","FFB238",.11f,.56f).SetFloat("_Smoothness",.98f);
            var ice=Mat("Glacier03","D1F4FF",.17f,.12f);
            ice.SetTexture("_BaseMap",FinishMap("Rime03",512,1024,m=>m.Frozen()));
            ice.SetFloat("_Smoothness",.91f);
            var resin=Mat("Polymer03","FFF0A5",.12f,.28f);
            resin.SetTexture("_BaseMap",FinishMap("Amber03",512,512,m=>m.Syrup()));
            resin.SetFloat("_Smoothness",.89f);
            room=new GameObject("03 | Material recovery bay").transform;
            player=Installed("Player",new(-5.5f,12.04f,-17.4f)).GetComponent<PlayerController>();
            Dress(player,3,"ТРЕНИЕ И УПРУГОСТЬ","На льду разгоняет сам склон.");
            var banner=player.hand.hud.banner.GetComponent<RectTransform>();
            banner.anchorMin=banner.anchorMax=new(.16f,.89f);Record(banner);
            run=player.gameObject.AddComponent<SurfaceDetector>();
            run.checkpoint=Obj("Test bench respawn",room,new(5.5f,7.31f,15.16f)).transform;
            run.finish=Obj("Arrival",room,new(4,-2.19f,-18.52f)).transform;
            run.finish.rotation=Quaternion.Euler(0,180,0);
            run.checkpoint.rotation=Quaternion.Euler(0,180,0);
            ChamberShell03();
            run.first=Chute(new(-5.5f,12,-12),1);
            run.second=Chute(new(5.5f,7.25f,10),-1);
            run.trainer=Spring03(new(-5.5f,7.5f,1.16f),3.62f,2.32f,false);
            run.carriage=Spring03(new(5.5f,2.75f,-6.32f),3.62f,2.2f,false);
            run.kicker=Spring03(new(3.68f,-2.72f,-12.33f),1.83f,1.91f,true);
            Console03();
            Catch03();
            Decor03();
            Record(run);End();
        }

        void Entry03()
        {
            var frame=Obj("Cold lock",room,new(-5.5f,12,-19.65f)).transform;
            Box("Lock backing",new(0,1.6f,-.49f),new(3.64f,3.2f,.42f),"Steel",frame,true);
            Box("Upper bay",new(0,4.62f,-.16f),new(10.6f,2.84f,.64f),"Naval",frame,true);
            Box("Header",new(0,3.32f,.16f),new(10.58f,.21f,.15f),"Steel",frame);
            Box("Recessed light",new(0,3.21f,.22f),new(2.1f,.035f,.07f),"Lamp",frame);
            for(int side=-1;side<=1;side+=2){
                Box("Lock return",new(3.55f*side,1.58f,-.19f),new(3.51f,3.26f,.59f),"Steel",frame,true);
                for(int j=0;j<2;j++)
                    Box("Enamel",new((2.69f+1.72f*j)*side,1.67f,.127f),new(1.695f,2.94f,.08f),"WallPanel",frame);
                Box("Sill guard",new(3.55f*side,.12f,.13f),new(3.48f,.22f,.09f),"Dark",frame);
                Box("Service rail",new(1.89f*side,1.6f,.18f),new(.12f,3.18f,.15f),"Dark",frame);
                for(int j=0;j<6;j++)Box("Extract",new(2.72f*side,4.1f+j*.15f,.18f),new(2.2f,.077f,.07f),"Dark",frame);
            }
            Glow(new(-5.5f,14.85f,-18.4f),"Lamp",5,4);
        }

        void ChamberShell03()
        {
            Deck02("Launch platform",-5.5f,12,-16,10,8);
            Deck02("Test bench",0,7.25f,15,22,10);
            Deck02("Receiving lip",-5.5f,7.25f,9.41f,8,1.18f);
            Deck02("Discharge",4,-2.25f,-20.43f,8,7.14f);
            Installed("Door",new(-5.5f,12,-19.65f));
            Entry03();
            for(int side=-1;side<=1;side+=2){
                int end=side==1?20:-24;
                Collider(room.gameObject,new(.22f,26,44),new(side*11,6,-2));
                Collider(room.gameObject,new(22,26,.22f),new(0,6,end));
                for(int y=-6;y<18;y+=3){
                    for(int z=-23;z<20;z+=2)Kit(y==6?"Wall_2x3":"Wall_2x3_Plain",new(side*11,y,z),side*90,"Panel");
                    for(int x=-10;x<=10;x+=2)Kit("Wall_2x3_Plain",new(x,y,end),side==1?0:180,"Panel");
                }
                for(int z=-21;z<=19;z+=8){
                    float x=side*10.71f;
                    Box("Stanchion",new(x,6,z),new(.47f,24,.52f),"Steel",room);
                    Box("Wall strip",new(x-side*.25f,8.1f,z),new(.045f,8.3f,.125f),"Lamp",room);
                    Box("Ceiling beam",new(0,17.38f,z+side*.24f),new(22,.49f,.23f),"Naval",room);
                }
                Rail02(new(-5.5f+4.82f*side,12,-19.43f),new(-5.5f+4.82f*side,12,-12.1f));
                Rail02(new(4+3.82f*side,-2.25f,-23.52f),new(4+3.82f*side,-2.25f,-17));
                for(int i=0;i<3;i++){
                    Box("Return duct",new(side*10.4f,14.7f+i*.43f,-2),new(.54f,.38f,43.86f),i==1?"Naval":"Steel",room);
                    Box("Refrigerant",new(side*10.28f,3.2f+i*.52f,-2),new(.61f,.47f,43.86f),i==1?"CyanGlow":"Dark",room);
                }
            }
            Rail02(new(-10.2f,12,-12.14f),new(-7.78f,12,-12.14f));
            Rail02(new(-3.22f,12,-12.14f),new(-.82f,12,-12.14f));
            Rail02(new(-1.51f,7.25f,10.09f),new(3.1f,7.25f,10.09f));
            Rail02(new(7.91f,7.25f,10.09f),new(10.58f,7.25f,10.09f));
            Rail02(new(-9.32f,7.25f,8.99f),new(-9.32f,7.25f,10));
            Box("Roof",new(0,18.22f,-2),new(22,.46f,44),"Dark",room,true);
            Box("Central divider",new(0,5.75f,-6),new(.66f,21.5f,30.28f),"Naval",room,true);
            for(int z=-18;z<=8;z+=5){
                Box("Divider rib",new(0,5.6f,z),new(.95f,21.43f,.42f),"Steel",room);
                for(int s=-1;s<2;s+=2)
                    Box("Band",new(.49f*s,8.3f,z),new(.036f,5.86f,.12f),"Lamp",room);
            }
            Box("Catch basin",new(0,-6.48f,-2),new(22,.41f,44),"Ink",room);
            Trigger("Recovery",new(0,-6,-2),new(22,1.54f,44)).AddComponent<KillZone>();
            Trigger("Below trainer",new(-5.5f,2.8f,1),new(10.7f,1.26f,23)).AddComponent<KillZone>();
            Box("Intake",new(-5.5f,3.1f,-16),new(9.91f,16.78f,7.97f),"Dark",room,true);
            Box("Turn bulkhead",new(0,.25f,15),new(21.91f,12.98f,9.94f),"Steel",room,true);
            for(int j=0;j<6;j++)Box("Cold air inlet",new(-5.5f,6.21f-j*.32f,9.92f),new(7,.23f,.13f),"Dark",room);
            Box("Far sign",new(-5.5f,11.38f,19.81f),new(9.66f,7.19f,.18f),"Naval",room);
            Label(room,"03",new(-5.5f,11.68f,19.68f),3.24f,Color.white);
            Label(room,"ИСПЫТАНИЯ МАТЕРИАЛОВ",new(-5.5f,9.15f,19.66f),.32f,new(.54f,.81f,.89f));
            for(int i=0;i<5;i++){
                Box("Outbound inlay",new(-3.27f+1.55f*i,7.264f,15.35f),new(1.28f,.018f,.078f),"Amber",room);
            }
            foreach(int s in new[]{1,-1})Box("Chevron",new(4.09f,7.265f,15.36f+s*.27f),new(.91f,.021f,.084f),"Orange",room).transform.Rotate(0,44*s,0);
        }

        Transform Chute(Vector3 start,int sign)
        {
            var a=Obj("Ice channel",room,start).transform;
            var line=new Vector3(0,-3,10*sign);
            a.rotation=Quaternion.LookRotation(line.normalized,Vector3.up);
            float len=line.magnitude;
            Box("Cooling plate",new(0,-.35f,len/2),new(4.56f,.3f,len),"Steel",a);
            var sheet=Box("Glacial ice",new(0,-.112f,len/2),new(4.31f,.224f,len),"Glacier03",a,true);
            sheet.GetComponent<BoxCollider>().sharedMaterial=AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(Root+"Materials/Ice.physicMaterial");
            foreach(int s in new[]{-1,1}){
                Box("Drain",new(2.21f*s,.037f,len/2),new(.23f,.33f,len),"Naval",a);
                Box("Cold cathode",new(2.21f*s,.214f,len/2),new(.089f,.028f,len),"CyanGlow",a);
                for(int i=0;i<9;i++){
                    float z=.31f+i*1.19f;
                    Box("Frost ridge",new(s*2.055f,.014f,z),new(.152f,.045f+.024f*(i%3),.62f+.14f*(i%3)),"Frost03",a).transform.Rotate(0,s*4,0);
                    Box("Clamp",new(s*2.28f,.026f,z),new(.29f,.47f,.13f),"Steel",a);
                }
                Glow(start+line*.42f+Vector3.up*1.27f+Vector3.right*2.1f*s,"CyanGlow",2.8f,4);
            }
            return a;
        }

        BouncePad Spring03(Vector3 at,float width,float depth,bool angled)
        {
            var baseplate=Obj(angled?"Return spring":"Impulse bed",room,at);
            var pad=baseplate.AddComponent<BouncePad>();
            pad.halfWidth=width/2;pad.halfDepth=depth/2;pad.angled=angled;
            var plate=Obj("Membrane",baseplate.transform,new(0,-.35f,0)).transform;
            pad.plate=plate;
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Art/Models/Chamber03/bounce_pad.fbx");
            var model=(GameObject)PrefabUtility.InstantiatePrefab(prefab,plate);
            foreach(var renderer in model.GetComponentsInChildren<Renderer>()){
                renderer.sharedMaterials=renderer.sharedMaterials.Select(mat=>palette[Surface(mat.name,"bounce_pad")]).ToArray();Record(renderer);
            }
            var size=BoundsOf(model).size;
            plate.localScale=new(width/size.x,.35f/size.y,depth/size.z);
            plate.localPosition+=at-Vector3.up*.175f-BoundsOf(model).center;
            Box("Base",new(0,-.55f,0),new(width+.05f,.35f,depth+.08f),"Dark",baseplate.transform);
            foreach(int s in new[]{1,-1}){
                Box("Contact stripe",new(s*(width*.5f-.086f),.018f,0),new(.127f,.026f,depth-.08f),"Orange",baseplate.transform);
                Box("Front stripe",new(0,.017f,s*(depth*.5f-.08f)),new(width-.23f,.025f,.132f),"Orange",baseplate.transform);
            }
            if(!angled && at.x>0){
                for(int s=-1;s<=1;s+=2){
                    Box("Rail",new(at.x+s*1.32f,at.y-.89f,-3.31f),new(.32f,.37f,9.48f),"Steel",room);
                    Box("Rail insert",new(at.x+s*1.32f,at.y-.69f,-3.31f),new(.11f,.048f,9.42f),"Amber",room);
                    for(int j=0;j<5;j++)Box("Stop",new(at.x+s*1.64f,at.y-.67f,-6.32f+j*1.62f),new(.26f,.2f,.14f),"Lamp",room);
                    Box("Roller",new(s*1.29f,-.65f,0),new(.57f,.39f,depth*.76f),"Steel",baseplate.transform);
                }
            }else Box("Damper",new(at.x,(at.y-6.68f)/2,at.z),new(width*.55f,at.y+5.3f,depth*.53f),"Steel",room);
            if(angled){
                plate.localRotation=Quaternion.Euler(-12,0,0);
                foreach(int side in new[]{-1,1})Box("Angle mount",new(side*.71f,-.24f,0),new(.08f,.37f,1.98f),"Amber",baseplate.transform);
            }
            pad.pulse=Glow(at+Vector3.up*.88f,"Orange",2,3.1f);
            pad.pulse.transform.SetParent(baseplate.transform,true);
            return pad;
        }

        void Console03()
        {
            var desk=Obj("Linear carriage controls",room,new(2.04f,7.25f,11.47f)).transform;
            desk.rotation=Quaternion.Euler(0,180,0);
            Box("Foot",new(0,.08f,0),new(1.56f,.16f,.83f),"Dark",desk);
            Box("Stand",new(0,.71f,0),new(.8f,1.35f,.35f),"Naval",desk,true);
            Box("Housing",new(0,1.34f,0),new(1.87f,1.17f,.42f),"WallPanel",desk,true);
            Box("Fascia",new(0,1.35f,-.217f),new(1.77f,1.067f,.043f),"Dark",desk);
            Label(desk,"КАРЕТКА",new(-.29f,1.69f,-.25f),.096f,Color.white);
            run.scale=Label(desk,"01",new(.53f,1.67f,-.25f),.18f,Color.cyan);
            run.lamps=new Renderer[5];run.unlit=palette["Steel"];run.lit=palette["Orange"];
            for(int i=0;i<5;i++)run.lamps[i]=Box("Position",new(-.57f+i*.288f,1.476f,-.251f),new(.24f,.045f,.012f),"Steel",desk).GetComponent<Renderer>();
            for(int i=-1;i<=1;i++){
                Box("Socket",new(i*.55f,1.21f,-.269f),new(.47f,.38f,.09f),"Ink",desk);
                var k=Box("Control",new(i*.55f,1.21f,-.33f),new(.394f,.29f,.078f),i==0?"Orange":"Steel",desk,true);
                var b=k.AddComponent<TrackControl>();b.direction=i;b.rig=run;
                Label(desk,i==0?"ТЕСТ":i<0?"−":"+",new(i*.55f,1.216f,-.376f),i==0 ? .074f : .136f,Color.white);
            }
            Label(desk,"ПРОБНЫЙ ГРУЗ",new(0,.934f,-.247f),.065f,Color.white);
            var panel=Plate(player.hand.hud.transform,"Test camera",.5f,574,365);
            panel.anchorMin=panel.anchorMax=Vector2.one;
            panel.anchoredPosition=new(-303,-191);panel.localScale=Vector3.one*.89f;
            panel.SetAsFirstSibling();
            run.preview=panel;
            run.feed=Rect("Feed",panel,new(556,313),.555f).gameObject.AddComponent<UnityEngine.UI.RawImage>();
            run.feed.raycastTarget=false;
            UI(panel,"ID",new(551,32),.063f,mono,18,"03   /   ПРОБНЫЙ СПУСК");
            panel.gameObject.SetActive(false);
            var cam=Obj("Trial camera",room,new(9.76f,5.12f,-3.3f)).AddComponent<Camera>();
            cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.017f,.047f,.062f);
            cam.enabled=false;cam.orthographic=true;cam.orthographicSize=3.53f;
            cam.transform.LookAt(new Vector3(5.5f,3.06f,-3.3f));
            cam.nearClipPlane=.1f;cam.farClipPlane=10;
            run.inspection=cam;
            var sample=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            sample.name="Calibration load";
            Object.DestroyImmediate(sample.GetComponent<SphereCollider>());
            sample.transform.SetParent(room,false);sample.transform.localScale=Vector3.one*.46f;
            sample.GetComponent<Renderer>().sharedMaterial=palette["Orange"];
            sample.AddComponent<Rigidbody>().isKinematic=true;
            var trail=sample.AddComponent<TrailRenderer>();
            trail.sharedMaterial=palette["Orange"];trail.time=1.22f;trail.startWidth=.09f;trail.endWidth=.008f;
            run.sample=sample.transform;run.trail=trail;
            sample.SetActive(false);
        }

        void Catch03()
        {
            var t=Obj("Polymer spill",room,new(5.5f,0,-12.85f)).transform;
            run.resin=t.gameObject.AddComponent<StickyWall>();
            Box("Resin tank",new(0,6.93f,-.77f),new(6.22f,10.96f,1.4f),"Naval",t,true);
            Box("Film",new(0,4.16f,.002f),new(5.7f,5.32f,.136f),"Polymer03",t);
            Box("Spill lip",new(0,6.81f,.12f),new(5.75f,.26f,.39f),"Syrup03",t);
            var rng=new System.Random(534);
            for(int i=0;i<28;i++){
                float x=-2.69f+i*.199f;
                float h=(float)rng.NextDouble()*1.43f+.12f;
                Box("Droplet",new(x,6.78f-h*.5f,.119f),new(.06f+.1f*(i%2),h,.097f),i%3==1?"Honey03":"Syrup03",t);
                float tail=.09f+.36f*(float)rng.NextDouble();
                Box("Bead",new(x,1.52f-tail/2,.041f),new(.042f,tail,.045f),"Syrup03",t);
            }
            foreach(int s in new[]{-1,1}){
                Box("Flange",new(2.99f*s,4.28f,.035f),new(.24f,5.8f,.2f),"Steel",t);
                Box("Gauge",new(2.99f*s,4.15f,.154f),new(.084f,4.95f,.033f),"Lamp",t);
                Box("Return pipe",new(2.41f*s,9.76f,.072f),new(.29f,5.77f,.44f),"Steel",t);
                Box("Alignment",new(-1.82f+.83f*s,2.04f,.12f),new(.074f,1.07f,.09f),"Frost03",t);
            }
            Label(t,"ПОЛИМЕР   /   03",new(0,8.56f,0),.36f,Color.white,180);
            Label(t,"III",new(0,7.63f,0),.19f,Color.yellow,180);
            run.contact=Glow(new(4.1f,3.6f,-11.5f),"Honey03",1,6);
            Glow(new(3.65f,-.8f,-11.28f),"Lamp",5,5);
            var door=Installed("Door",new(4,-2.25f,-21.03f)).GetComponent<Door>();
            run.door=door;
            run.gate=Trigger("Discharge gate",new(4,-1.03f,-22.98f),new(3,2.55f,.85f));
            run.gate.AddComponent<LevelExit>();run.gate.SetActive(false);
            foreach(int s in new[]{1,-1}){
                Box("Jamb",new(4+s*3,-.65f,-21.03f),new(2.51f,3.2f,.41f),"Naval",room,true);
                Box("Seal",new(4+s*1.7f,-.65f,-21.14f),new(.079f,3.21f,.068f),"Lamp",room);
                Box("Chute",new(4+s*1.76f,-.65f,-22.56f),new(.26f,3.55f,2.94f),"Dark",room,true);
            }
            Box("Header",new(4,1.3f,-21.03f),new(8,.91f,.48f),"Steel",room,true);
            Box("Darkness",new(4,-.65f,-23.61f),new(4.2f,4.2f,.21f),"Ink",room);
            Label(room,"ВЫХОД",new(4,1.3f,-20.76f),.31f,Color.white,180);
            Glow(new(4,.6f,-18),"Lamp",14,7);
        }

        void Decor03()
        {
            Lighting();
            foreach(var part in room.Cast<Transform>().Where(t=>t.name.Contains("HangingLamp")).ToArray()){
                part.position+=new Vector3(Mathf.Sign(part.position.x)*3.8f,2.39f,0);
                Record(part);
            }
            var eye=Installed("ObserverRail",new(-7.25f,15.47f,5.88f));
            run.observer=eye.GetComponent<RailObserver>();run.observer.target=player.view;Record(run.observer);
            foreach(int s in new[]{-1,1}){
                Box("Drop rail",new(-7.25f+2.16f*s,16.63f,5.88f),new(.17f,2.36f,.29f),"Steel",room);
                Glow(new(5.4f*s,12,14.1f),"Lamp",28,10);
                Glow(new(5.5f*s,4.42f,-5.5f),"Lamp",12,8);
                for(int i=0;i<4;i++){
                    Print(room,"Seepage",new(10.835f*s,9.1f,-16+8*i),new(4.5f,4.3f),new(0,90*s,0),Ink("Seepage"));
                    Box("Well light",new(9.95f*s,-3,7-i*7),new(.27f,.11f,4),"CyanGlow",room);
                }
            }
            Glow(new(-5.5f,14.89f,-15.45f),"Lamp",19,9);
            Glow(new(2,10.19f,12),"Lamp",10,6);
            Glow(new(5.5f,8.21f,-10.33f),"Honey03",11,8);
            for(int i=0;i<2;i++){
                float x=i==0?-5.5f:5.5f;
                float y=i==0?12:7.25f;
                float z=i==0?-12:10;
                foreach(int s in new[]{-1,1}){
                    Box("Refrigerator",new(x+2.72f*s,y+.75f,z),new(1.02f,1.51f,1.29f),"WallPanel",room,true);
                    Box("Manifold",new(x+2.72f*s,y+1.54f,z),new(1.074f,.13f,1.37f),"Naval",room);
                    for(int j=0;j<6;j++)
                        Box("Vent",new(x+2.72f*s,y+.45f+.105f*j,z+(i==0?-.66f:.66f)),new(.67f,.052f,.049f),"Steel",room);
                    float sign=i==0?-1:1;
                    Box("Spine",new(x+2.72f*s,y+.12f,z),new(1.09f,.24f,1.34f),"Steel",room);
                    Box("Live",new(x+2.72f*s,y+1.27f,z+.665f*sign),new(.68f,.067f,.067f),"CyanGlow",room);
                    Box("Valve chest",new(x+2.72f*s,y+1.68f,z),new(.69f,.23f,.78f),"Steel",room);
                    Piece("Pipe_2m",new(x+2.72f*s,y+1.77f,z-sign*1.15f),new(0,90,0));
                    Box("Feed",new(x+2.71f*s,y+.58f,z-sign*2.18f),new(.24f,2.46f,.24f),"Steel",room);
                    Fx("Dust",room,new(x+2.08f*s,y+.53f,z));
                }
            }
            Print(room,"Scuffs",new(-5.4f,7.268f,12.65f),new(3.6f,1.37f),new(90,8,0),Ink("Slide"));
            Prop("Crate",new(-9.28f,7.25f,17.61f));Prop("Papers",new(-8.21f,7.27f,17.13f));
        }
    }
}
