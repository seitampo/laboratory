using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Lab.Editor
{
    public sealed partial class Chamber01Builder
    {
        GameObject Installed(string asset,Vector3 position,float yaw=0) =>
            Place(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Prefabs/"+asset+".prefab"),position,yaw);

        void BuildPotential()
        {
            Mat("Naval","163547",.37f);
            Mat("Amber","D67A2C",.28f);
            WornSurfaces();
            room=new GameObject("01 | Hydraulic test hall").transform;
            player=Installed("Player",new(0,.045f,-15.85f)).GetComponent<PlayerController>();
            Dress(player,1,"ПОТЕНЦИАЛ","Как связаны масса, высота и энергия удара?");
            var introPanel=player.hand.hud.banner.GetComponent<RectTransform>();
            introPanel.anchorMin=introPanel.anchorMax=new(.16f,.89f);
            Record(introPanel);
            var voice=player.GetComponent<AIVoice>();
            var logic=new GameObject("01 | Potential energy").AddComponent<Chamber01>();
            logic.player=player;
            logic.cube=Installed("WaterCube",new(-.31f,.04f,-12.4f),180).GetComponent<WaterCube>();
            logic.slab=Slab(player,voice);
            logic.slab.lesson=logic;
            Shell(logic);
            DeepShaft();
            Lighting();

            logic.low=PumpDeck(logic,-1,2,800);
            logic.high=PumpDeck(logic,1,5,500);
            Flight(-4.3f,0,-4.4f,2,3.4f);
            Flight(4.3f,0,-10.6f,2.5f,3.8f);
            Pad(new(4.3f,2.5f,-5.8f),3.2f,2);
            foreach(int sign in new[]{-1,1})
            {
                var x=4.3f+sign*1.57f;
                Box("Landing handrail",new(x,3.41f,-5.8f),new(.07f,.08f,2.03f),"Amber",room);
                Collider(room.gameObject,new(.08f,.92f,2),new(x,2.96f,-5.8f));
                Box("Landing support",new(x,1.16f,-5.8f),new(.14f,2.32f,.31f),"Steel",room,true);
            }
            Flight(4.3f,2.5f,-4.8f,2.5f,3.8f);
            Observation(logic);
            Monitor(logic);
            Traces(logic);
        }

        void Shell(Chamber01 logic)
        {
            for(int x=-8;x<=8;x+=2)
            for(int z=-18;z<=8;z+=2)
            {
                if(x!=0 || z!=2)
                {
                    var floor=Kit(Mathf.Abs(x)==8 || (Mathf.Abs(x)==2&&z>=0)?"FloorGrate_2x2":"Floor_2x2",new(x,0,z));
                    floor.transform.position-=Vector3.up*BoundsOf(floor).max.y;
                    Record(floor.transform);
                }
                Kit("Ceiling_2x2",new(x,15,z));
            }
            // Four continuous collision surfaces leave the two-metre throat clear.
            Collider(room.gameObject,new(18,.2f,20),new(0,-.1f,-9));
            Collider(room.gameObject,new(18,.2f,6),new(0,-.1f,6));
            foreach(int side in new[]{-1,1})
            {
                Collider(room.gameObject,new(8,.2f,2),new(side*5,-.1f,2));
                Collider(room.gameObject,new(.22f,15,28),new(side*9,7.5f,-5));
                Collider(room.gameObject,new(18,15,.22f),new(0,7.5f,-5+side*14));
                for(int tier=0;tier<5;tier++)
                {
                    string panel=tier==0?"Wall_2x3":"Wall_2x3_Plain";
                    for(int x=-8;x<=8;x+=2)Kit(panel,new(x,3*tier,-5+side*14),side>0?0:180,"Panel");
                    for(int z=-18;z<=8;z+=2)Kit(panel,new(9*side,3*tier,z),90*side,"Panel");
                }
                for(int z=-11;z<=7;z+=6)
                {
                    Box("Rib",new(side*8.71f,7.5f,z),new(.45f,15,.43f),"Steel",room,true);
                    Box("Light slot",new(side*8.47f,7,z),new(.04f,6.9f,.13f),"Lamp",room);
                }
                Box("Water main",new(side*8.37f,9.7f,-3),new(.47f,.43f,23.7f),"Dark",room);
                Box("Trunking",new(side*8.31f,9.33f,-3),new(.26f,.12f,23.7f),"Amber",room);
                Box("Toe rail",new(side*8.74f,.28f,-3),new(.33f,.56f,23.6f),"Naval",room);
                // Broken floor alignment marks terminate at the test surface.
                for(int z=-10;z<=0;z+=2)
                    Box("Guide inlay",new(side*1.16f,.009f,z),new(.052f,.012f,1.75f),"Amber",room);
            }
            foreach(int z in new[]{-11,-5,1,7})
            {
                Box("Truss",new(0,13.94f,z),new(17.65f,.61f,.39f),"Steel",room);
                Box("Lower flange",new(0,13.59f,z),new(17.8f,.1f,.55f),"Dark",room);
            }
            Installed("Door",new(0,0,-18.62f));
            foreach(int side in new[]{-1,1})
            {
                Box("Seal",new(side*1.79f,1.59f,-18.77f),new(.155f,3.18f,.27f),"Steel",room);
                Box("Door guide",new(side*1.79f,1.75f,-18.625f),new(.046f,1.78f,.029f),"Lamp",room);
                Box("Load alignment",new(side*.67f-.31f,.012f,-12.4f),new(.056f,.016f,1.36f),"Amber",room);
                foreach(int k in new[]{-1,1})
                    Box("Corner",new(side*.515f-.31f,.012f,-12.4f+.652f*k),new(.246f,.016f,.056f),"Amber",room);
            }
            Box("Door seal",new(0,3.22f,-18.77f),new(3.74f,.14f,.27f),"Steel",room);
            Glow(new(0,3.85f,-16.74f),"Lamp",8.6f,7.3f);
            Glow(new(-.7f,3,-13.1f),"Lamp",8,6);
        }

        void Flight(float x,float y,float z,float rise,float run)
        {
            const float w=3.2f;
            var steps=Kit("Stairs_3m",Vector3.zero);
            // The supplied rails extend past the top tread. Size the mesh by the steps alone.
            foreach(var piece in steps.GetComponentsInChildren<Renderer>())
                if(piece.name.StartsWith("Handrail")){piece.enabled=false;Record(piece);}
            var tread=steps.GetComponent<Renderer>();
            var b=tread.bounds;
            steps.transform.rotation=Quaternion.Euler(0,b.center.z<0?180:0,0);
            steps.transform.localScale=new(w/b.size.x,rise/b.size.y,run/b.size.z);
            b=tread.bounds;
            steps.transform.position=new(x-b.center.x,y-b.min.y,z-b.min.z);
            Record(steps.transform);
            float length=Mathf.Sqrt(rise*rise+run*run);
            var q=Quaternion.Euler(-Mathf.Atan2(rise,run)*Mathf.Rad2Deg,0,0);
            Vector3 center=new(x,y+rise*.5f,z+run*.5f);
            var ramp=Obj("Stair slope",room,center);
            ramp.transform.rotation=q;
            Collider(ramp,new(w,.14f,length),new(0,-.07f,0));
            foreach(int side in new[]{-1,1})
            {
                float dx=side*(w*.5f-.03f);
                // A recessed lower post lets players turn onto the stairs with a carried load.
                int first=y==0?1:0;
                float inset=first*length*.25f;
                Collider(ramp,new(.09f,.8f,length-inset),new(dx,.4f,inset*.5f));
                for(int j=first;j<=4;j++)
                    Box("Stanchion",new(x+dx,y+.43f+rise*j/4,z+run*j/4),new(.072f,.93f,.072f),"Steel",room);
                Box("Handrail",center+new Vector3(dx,.91f,0)+q*Vector3.forward*(inset*.5f),new(.082f,.08f,length+.05f-inset),"Amber",room).transform.rotation=q;
                Box("Stringer",center+new Vector3(dx,-.07f,0),new(.14f,.32f,length),"Dark",room).transform.rotation=q;
                Box("Step light",center+new Vector3(dx-side*.02f,.11f,0),new(.082f,.033f,length-.12f),"Lamp",room).transform.rotation=q;
            }
        }

        FillStation PumpDeck(Chamber01 logic,int side,int height,int capacity)
        {
            float x=side*4.3f;
            var deck=Obj("Pump deck / "+height+" m",room,new(x,height,2)).transform;
            GameObject Part(string n,Vector3 p,Vector3 size,string m,bool solid=false)=>Box(n,p,size,m,deck,solid);
            // The outer edge widens to accommodate the circulation plant.
            Part("Plinth",new(side*1,-height*.5f-.13f,.98f),new(6.54f,height-.26f,7.92f),"Naval",true);
            Part("Deck",new(side*1,-.13f,1),new(6.6f,.26f,8),"Floor",true);
            Part("Front fascia",new(side*1,-.25f,-3.02f),new(6.61f,.5f,.15f),"Dark");
            Part("Lip",new(-side*2.275f,-.12f,.99f),new(.07f,.24f,7.97f),"Amber");
            Part("Service door",new(side*2.85f,-height*.55f,-3),new(2.2f,height*.74f,.07f),"Steel");
            for(int i=0;i<5;i++)
                Part("Louver",new(side*2.85f,-height*.5f+i*.14f,-3.05f),new(1.86f,.065f,.085f),"Dark");
            for(int i=0;i<3;i++)
                Part("Supports",new(-side*2.26f,-height*.5f,i*3-2.84f),new(.15f,height-.12f,.27f),"Steel");
            // Leave the carriage path unobstructed and keep a view down to the plate.
            foreach(float z in new[]{-1.88f,1.88f})
            {
                Part("Kickplate",new(-side*2.24f,.09f,z),new(.12f,.18f,2.2f),"Dark");
                Part("Rail",new(-side*2.24f,.94f,z),new(.084f,.083f,2.2f),"Amber");
                foreach(float a in new[]{-.99f,.99f})
                    Part("Stanchion",new(-side*2.24f,.48f,z+a),new(.07f,.96f,.08f),"Steel");
                Collider(deck.gameObject,new(.1f,.95f,2.2f),new(-side*2.24f,.475f,z));
            }
            float lift=side>0 ? .76f : 0;
            if(lift>0)Part("Bracket",new(side*2.88f,lift*.5f,-2.89f),new(2.48f,lift,.16f),"Steel",true);
            Part("Elevation board",new(side*2.88f,lift+.66f,-2.89f),new(2.48f,1.34f,.16f),"Ink",true);
            Part("Board indicator",new(side*1.73f,lift+.66f,-2.985f),new(.046f,1.14f,.04f),"Orange");
            Label(deck,$"{height} м",new(side*2.9f,lift+.91f,-2.994f),.48f,Color.white);
            Label(deck,$"{capacity} л",new(side*2.9f,lift+.324f,-2.994f),.245f,new(.4f,.86f,1));
            var station=Installed("FillStation",deck.position,180).GetComponent<FillStation>();
            if(side>0)
            {
                // Keep the instrument on the outside, away from the moving fork.
                foreach(Transform part in station.transform)
                {
                    if(part!=station.gauge.transform && part.name!="Gauge column" && part.name!="Base"
                        && part.name!="Instrument casing" && part.name!="Power")continue;
                    var offset=part.localPosition;
                    offset.x=-offset.x;
                    part.localPosition=offset;
                    Record(part);
                }
            }
            station.lesson=logic;
            station.viewer=player.view;
            station.capacity=capacity;
            station.carriage=Obj("Transfer fork",deck,Vector3.zero).transform;
            foreach(int k in new[]{-1,1})
            {
                Part("Slideway",new(-side*.96f,.025f,k*.633f),new(2.63f,.048f,.117f),"Steel");
                Box("Fork",new(0,.073f,k*.632f),new(1.32f,.093f,.098f),"Dark",station.carriage);
                Box("Fork edge",new(0,.127f,k*.632f),new(1.3f,.022f,.08f),"Orange",station.carriage);
                Box("Lifting shoe",new(0,.043f,k*.484f),new(1.1f,.036f,.25f),"Steel",station.carriage);
            }
            float depth=3.35f;
            float h=capacity*.0045f;
            var vessel=Obj("Accumulator",deck,new(0,0,depth)).transform;
            Collider(vessel.gameObject,new(2.55f,h+1,2.55f),new(0,h*.5f+.5f,0));
            Drum("Foot",vessel,new(0,.31f,0),1.42f,.62f,"Dark");
            Drum("Sight glass",vessel,new(0,.62f+h*.5f,0),1.28f,h,"Glass");
            station.waterLine=Obj("Level",vessel,new(0,.62f,0)).transform;
            Drum("Water",station.waterLine,new(0,h*.5f,0),1.20f,h,"Water");
            for(int i=0;i<8;i++)
            {
                var a=Quaternion.Euler(0,i*45+22.5f,0);
                Box("Tie rod",new Vector3(0,.6f+h*.5f,0)+(a*Vector3.forward)*1.3f,new(.11f,h+.2f,.13f),"Steel",vessel).transform.localRotation=a;
            }
            foreach(float y in new[]{.62f,h+.62f})
            {
                Drum("Clamp",vessel,new(0,y,0),1.38f,.22f,"Steel");
                Drum("Seal",vessel,new(0,y+.15f,0),1.32f,.069f,"Dark");
            }
            Drum("Cover",vessel,new(0,h+.87f,0),1.21f,.28f,"Dark");
            Drum("Header",vessel,new(0,h+1.1f,0),.64f,.22f,"Steel");
            Drum("Uplink",vessel,new(0,(14-height+h+1.12f)/2,0),.23f,14-height-h-1.12f,"Steel");
            Drum("Takeoff",vessel,new(0,2.25f,-1.38f),.14f,.46f,"Steel",true);
            Part("Manifold",new(side*2.84f,1.5f,3.2f),new(2.84f,3,2.25f),"Dark",true);
            for(int i=0;i<3;i++)
            {
                float px=side*(2+i*.73f);
                Drum("Pipe",deck,new(px,(14-height)/2,3.3f),.22f,14-height,i==1?"Amber":"Steel");
                Drum("Collar",deck,new(px,3.33f,3.3f),.29f,.29f,"Dark");
            }
            Part("Fascia",new(side*2.85f,1.6f,2.04f),new(2.68f,2.53f,.1f),"Naval");
            for(int i=0;i<6;i++)
                Part("Compressor vent",new(side*2.85f,1.05f+i*.155f,1.968f),new(1.73f,.086f,.08f),"Ink");
            Part("Pilot",new(side*2.85f,2.55f,1.968f),new(1.72f,.046f,.07f),"Lamp");
            Glow(new(x,height+3,-.26f),"Lamp",8,6);
            Record(station);
            return station;
        }

        void Observation(Chamber01 logic)
        {
            var bay=Obj("Observation gallery",room,new(0,0,4.38f)).transform;
            Box("Abutment",new(0,2.81f,1.65f),new(4.05f,5.62f,3.3f),"Naval",bay,true);
            Box("Readout",new(0,2.35f,-.065f),new(3.82f,1.5f,.18f),"Ink",bay);
            logic.caption=Label(bay,"ПРОЧНОСТЬ ПЛИТЫ",new(0,2.69f,-.17f),.153f,new(.64f,.8f,.88f));
            logic.instrument=Label(bay,$"≥ {logic.slab.threshold/1000:F0} кДж",new(0,2.14f,-.17f),.305f,new(1,.67f,.3f));
            Box("Energy panel",new(0,3.575f,-.034f),new(3.88f,.76f,.14f),"Steel",bay);
            Label(bay,"E = m · g · h",new(0,3.575f,-.141f),.225f,Color.white);
            logic.pathLights=new Renderer[2];
            logic.openColor=palette["CyanGlow"];
            logic.shaftGlow=Glow(new(0,.64f,2),"CyanGlow",0,5.7f);
            foreach(int i in new[]{-1,1})
            {
                Box("Meter well",new(i*1.88f,2.8f,-.13f),new(.14f,5.6f,.25f),"Dark",bay);
                for(int m=0;m<=5;m++)
                    Box("Graduation",new(i*1.87f,m+.05f,-.267f),new(.19f,.055f,.03f),"Lamp",bay);
                Box("Runway",new(i*1.19f,.025f,-2.38f),new(.099f,.047f,2.28f),"Steel",bay);
                logic.pathLights[(i+1)/2]=Box("Surface marker",new(i*1.19f,.054f,-2.38f),new(.052f,.016f,2.19f),"Orange",bay).GetComponent<Renderer>();
            }
            Box("Gallery",new(0,7.08f,2.3f),new(5.25f,3.25f,3.6f),"Ink",bay);
            Box("Lightbox",new(0,7.24f,.525f),new(4.82f,2.6f,.1f),"Naval",bay);
            Box("Smoked glass",new(0,7.24f,.376f),new(4.78f,2.57f,.065f),"Glass",bay);
            for(int i=-1;i<=1;i++)
                Box("Mullion",new(1.47f*i,7.24f,.3f),new(.085f,2.8f,.13f),"Steel",bay);
            Box("Overhang",new(0,5.69f,.32f),new(5.28f,.39f,2.97f),"Steel",bay);
            Box("Slot",new(0,5.67f,-1.18f),new(3.92f,.063f,.04f),"Lamp",bay);
            Box("Identification",new(0,10.34f,1.91f),new(5.25f,3.38f,3.18f),"Naval",bay);
            Label(bay,"01",new(0,10.34f,.29f),1.85f,Color.white);
            logic.observer=InspectionGantry();
            var intro=logic.gameObject.AddComponent<ChamberIntro>();
            intro.head=logic.observer.head;intro.lens=logic.observer.lens;
            intro.player=player.view;intro.voice=player.GetComponent<AIVoice>();intro.slab=logic.slab;
            logic.workLights=new[]{
                Glow(new(0,2.4f,.32f),"Lamp",7,5.9f),
                Glow(new(-3.2f,4.4f,-4.2f),"Lamp",10,8),
                Glow(new(3.5f,5.5f,-6.7f),"Lamp",11,8)
            };
        }

        void Monitor(Chamber01 logic)
        {
            var canvas=player.hand.hud.transform;
            var panel=Plate(canvas,"Drop camera",.5f,402,274);
            panel.anchorMin=panel.anchorMax=Vector2.one;
            panel.anchoredPosition=new(-236,-174);
            logic.monitor=panel.gameObject;
            logic.inspection=Obj("Inspection camera",null,new(0,2.6f,-1.9f)).AddComponent<Camera>();
            logic.inspection.fieldOfView=42;
            logic.inspection.nearClipPlane=.1f;
            logic.inspection.farClipPlane=40;
            logic.inspection.enabled=false;
            logic.feed=Rect("Live",panel,new(384,216),.57f).gameObject.AddComponent<RawImage>();
            logic.feed.raycastTarget=false;
            logic.reading=UI(panel,"Result",new(382,38),.09f,mono,18);
            panel.SetAsFirstSibling();
            panel.gameObject.SetActive(false);
            var recall=Plate(canvas,"Recovery",.5f,284,42);
            recall.anchorMin=recall.anchorMax=new(1,0);
            recall.anchoredPosition=new(-176,59);
            logic.recall=UI(recall,"Recall",new(272,38),.5f,semi,18);
            recall.SetAsFirstSibling();
            recall.gameObject.SetActive(false);
        }
    }
}
