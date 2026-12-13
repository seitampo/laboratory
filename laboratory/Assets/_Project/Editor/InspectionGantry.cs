using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace Lab.Editor
{
    public sealed partial class Chamber01Builder
    {
        // Profiles run from the back of the casing to the glass, along local -Z.
        // Duplicate the vertices at each change in slope for crisp machined edges.
        GameObject Turned(Transform parent,string part,string key,params Vector2[] profile)
        {
            const int n=32;
            var points=new List<Vector3>();
            var faces=new List<int>();
            var uv=new List<Vector2>();
            for(int j=0;j<profile.Length-1;j++)
            {
                int start=points.Count;
                for(int i=0;i<=n;i++)
                {
                    float a=Mathf.PI*2*i/n;
                    for(int k=0;k<2;k++)
                    {
                        var p=profile[j+k];
                        points.Add(new(p.x*Mathf.Cos(a),p.x*Mathf.Sin(a),p.y));
                        uv.Add(new((float)i/n,(j+k)/(float)(profile.Length-1)));
                    }
                    if(i==n)break;
                    int b=start+i*2;
                    if(profile[j].x>0)faces.AddRange(new[]{b,b+1,b+2});
                    if(profile[j+1].x>0)faces.AddRange(new[]{b+1,b+3,b+2});
                }
            }
            return BakedMesh(part,parent,"Optic_"+part,points,faces,uv,palette[key]);
        }

        GameObject BakedMesh(string name,Transform parent,string asset,List<Vector3> vertices,
            List<int> triangles,List<Vector2> coords,Material material)
        {
            string path=SurfaceFolder+asset+".asset";
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(!mesh)
            {
                mesh=new Mesh{name=asset};
                AssetDatabase.CreateAsset(mesh,path);
            }
            mesh.Clear();
            mesh.SetVertices(vertices);mesh.SetTriangles(triangles,0);mesh.SetUVs(0,coords);
            mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();
            EditorUtility.SetDirty(mesh);
            var g=Obj(name,parent,Vector3.zero);
            g.AddComponent<MeshFilter>().sharedMesh=mesh;
            g.AddComponent<MeshRenderer>().sharedMaterial=material;
            return g;
        }

        RailObserver InspectionGantry()
        {
            Mat("OpticalBlue","11576D",.56f,.21f);
            Mat("Aperture","35E3FF",.08f,1.75f);
            Mat("SmokedOptic","040F18",.51f);
            var unit=new GameObject("ObserverRail");
            var root=unit.transform;
            var sensor=unit.AddComponent<RailObserver>();
            Box("Rack",new(0,.03f,0),new(4.95f,.128f,.42f),"Dark",root);
            foreach(int s in new[]{-1,1})
            {
                Box("Guide",new(0,-.04f,s*.15f),new(4.71f,.075f,.077f),"Steel",root);
                Box("End stop",new(s*2.37f,-.046f,0),new(.19f,.21f,.46f),"Steel",root);
                Box("Warning band",new(s*2.28f,-.093f,-.006f),new(.056f,.14f,.46f),"Amber",root);
            }
            var carriage=sensor.trolley=Obj("Carriage",root,new(1.43f,-.127f,0)).transform;
            Box("Motor",Vector3.zero,new(.93f,.16f,.54f),"Steel",carriage);
            Box("Cap",new(0,-.024f,-.278f),new(.72f,.088f,.04f),"WallPanel",carriage);
            Drum("Yaw race",carriage,new(0,-.125f,0),.29f,.107f,"Ink");
            Drum("Encoder",carriage,new(0,-.178f,0),.254f,.043f,"Orange");
            var pan=sensor.pan=Obj("Azimuth",carriage,new(0,-.843f,0)).transform;
            Drum("Hub",pan,new(0,.607f,0),.221f,.105f,"Steel");
            Box("Fork",new(0,.535f,0),new(1.19f,.113f,.213f),"Dark",pan);
            foreach(int s in new[]{-1,1})
            {
                Box("Yoke",new(.543f*s,.272f,0),new(.109f,.56f,.205f),"Steel",pan);
                Box("Ceramic insert",new(.543f*s,.332f,-.102f),new(.076f,.325f,.034f),"WallPanel",pan);
                void Axle(float offset,float radius,float thick,string mat)
                {
                    var cap=Drum("Pivot",pan,new(offset*s,0,0),radius,thick,mat);
                    cap.transform.localRotation=Quaternion.Euler(0,0,90);
                }
                Axle(.489f,.132f,.184f,"Dark");
                Axle(.569f,.161f,.101f,"WallPanel");
                Axle(.624f,.112f,.029f,"Steel");
                Axle(.645f,.079f,.021f,"Amber");
                Axle(.66f,.053f,.019f,"Dark");
            }

            var head=sensor.head=Obj("Pitch",pan,Vector3.zero).transform;
            Turned(head,"Rear","Dark",new(0,.383f),new(.232f,.383f),new(.395f,.246f),new(.407f,.158f));
            Turned(head,"BackShell","WallPanel",new(.407f,.169f),new(.443f,.152f),new(.455f,.08f),new(.455f,-.058f),new(.42f,-.08f));
            Turned(head,"Band","Ink",new(.419f,-.07f),new(.434f,-.081f),new(.434f,-.114f),new(.41f,-.124f));
            Turned(head,"Face","WallPanel",new(.408f,-.118f),new(.455f,-.135f),new(.455f,-.246f),new(.415f,-.316f),new(.371f,-.333f));
            Turned(head,"Barrel","Ink",new(.37f,-.295f),new(.391f,-.34f),new(.391f,-.418f),new(.356f,-.46f),new(.277f,-.46f),new(.271f,-.394f));
            Turned(head,"Rim","Steel",new(.392f,-.349f),new(.4f,-.356f),new(.4f,-.374f),new(.392f,-.38f));
            Turned(head,"Guide","Aperture",new(.346f,-.461f),new(.335f,-.464f));
            Turned(head,"Seal","OpticalBlue",new(.277f,-.445f),new(.251f,-.426f),new(.231f,-.41f));
            var lens=sensor.lens=Turned(head,"Iris","Aperture",new(.254f,-.421f),new(.211f,-.439f),new(.084f,-.45f),new(0,-.45f)).transform;
            var iris=sensor.bezel=Obj("Focus ring",head,Vector3.zero).transform;
            for(int i=0;i<24;i++)
            {
                var q=Quaternion.Euler(0,0,15*i);
                bool longMark=i%6==0;
                Box("Index",q*new Vector3(0,.305f,-.462f),new(.014f,longMark ? .042f:.02f,.006f),
                    longMark?"Lamp":"Steel",iris).transform.localRotation=q;
            }
            var pupil=sensor.pupil=Obj("Pupil",head,new(0,0,-.45f)).transform;
            Turned(pupil,"Diaphragm","OpticalBlue",new(.178f,.018f),new(.176f,-.006f),new(.151f,-.014f));
            Turned(pupil,"Glass","SmokedOptic",new(.153f,-.012f),new(.125f,-.027f),new(.078f,-.036f),new(0,-.038f));
            Drum("Glint",pupil,new(-.069f,.063f,-.035f),.021f,.006f,"Lamp",true);
            Drum("Reflection",pupil,new(-.029f,.095f,-.033f),.008f,.006f,"CyanGlow",true);
            foreach(int s in new[]{-1,1})
            {
                var rail=Quaternion.Euler(0,0,s*36);
                Box("Access latch",rail*new Vector3(0,.45f,-.037f),new(.092f,.031f,.247f),"Dark",head).transform.localRotation=rail;
                Box("Latch tab",rail*new Vector3(0,.468f,-.099f),new(.058f,.013f,.063f),"Amber",head).transform.localRotation=rail;
            }
            var spill=sensor.pool=Obj("Inspection light",head,new(0,0,-.51f)).AddComponent<Light>();
            spill.type=LightType.Spot;spill.color=new Color(.25f,.84f,1);
            spill.transform.localRotation=Quaternion.Euler(0,180,0);
            spill.range=29;spill.spotAngle=12;spill.intensity=0;spill.shadows=LightShadows.None;
            pan.localRotation=Quaternion.Euler(0,-39,0);
            head.localRotation=Quaternion.Euler(-24,0,0);
            var instance=Place(Save(unit),new(0,5.53f,3.38f)).GetComponent<RailObserver>();
            instance.target=player.view;
            Record(instance);
            return instance;
        }
    }
}
