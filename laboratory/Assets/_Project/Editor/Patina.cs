using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using System.IO;
using System.Collections.Generic;

namespace Lab.Editor
{
    public sealed partial class Chamber01Builder
    {
        // All art is baked at edit time. The saved scene uses ordinary Lit materials.
        const string SurfaceFolder=Root+"Art/Chamber01/";
        readonly Dictionary<Material,Material> finishes=new();
        Texture2D FinishMap(string name,int w,int h,Action<InkMap> paint)
        {
            string file=SurfaceFolder+name+".png";
            var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(file);
            if(texture)return texture;
            var ink=new InkMap(w,h);
            paint(ink);
            var t=new Texture2D(w,h,TextureFormat.RGBA32,false);
            t.SetPixels32(ink.pixels);
            t.Apply();
            File.WriteAllBytes(file,t.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(t);
            AssetDatabase.ImportAsset(file,ImportAssetOptions.ForceSynchronousImport);
            var imp=(TextureImporter)AssetImporter.GetAtPath(file);
            imp.alphaIsTransparency=true;
            imp.wrapMode=TextureWrapMode.Clamp;
            imp.anisoLevel=5;
            imp.textureCompression=TextureImporterCompression.Uncompressed;
            imp.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(file);
        }

        Material Finish(string key,Texture2D map,Material basis=null,bool overlay=false)
        {
            var file=SurfaceFolder+key+".mat";
            var m=AssetDatabase.LoadAssetAtPath<Material>(file);
            if(!m)
            {
                m=basis?new Material(basis):new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(m,file);
            }
            m.SetTexture("_BaseMap",map);
            if(!basis)m.SetFloat("_Smoothness",.19f);
            if(overlay)
            {
                m.SetFloat("_BlendModePreserveSpecular",0);
                m.SetFloat("_SpecularHighlights",0);
                m.SetFloat("_EnvironmentReflections",0);
                m.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
                m.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");
                m.SetFloat("_Surface",1);m.SetFloat("_ZWrite",0);
                m.SetFloat("_SrcBlend",(float)BlendMode.SrcAlpha);
                m.SetFloat("_DstBlend",(float)BlendMode.OneMinusSrcAlpha);
                m.SetOverrideTag("RenderType","Transparent");
                m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                m.SetShaderPassEnabled("ShadowCaster",false);
                m.renderQueue=3000;
            }
            EditorUtility.SetDirty(m);
            return m;
        }

        void WornSurfaces()
        {
            Folder("Art/Chamber01");
            var enamel=FinishMap("Brush",512,512,map=>map.Weather(false));
            var alloy=FinishMap("Abrasion",512,512,map=>map.Weather(true));
            foreach(var key in new[]{"WallPanel","Floor","Steel","Dark","Naval","Amber"})
            {
                var src=palette[key];
                var finish=Finish("Used_"+key,key=="WallPanel"?enamel:alloy,src);
                finishes[src]=finish;
                palette[key]=finish;
            }
        }

        void AgeEquipment(GameObject asset)
        {
            foreach(var r in asset.GetComponentsInChildren<MeshRenderer>(true))
            {
                if(!r.sharedMaterial||!finishes.TryGetValue(r.sharedMaterial,out var aged))continue;
                r.sharedMaterial=aged;
                Record(r);
            }
        }

        Transform Print(Transform frame,string name,Vector3 p,Vector2 size,Vector3 angles,Material ink)
        {
            var g=GameObject.CreatePrimitive(PrimitiveType.Quad);
            UnityEngine.Object.DestroyImmediate(g.GetComponent<Collider>());
            g.name=name;
            var t=g.transform;
            t.SetParent(frame,false);
            t.localPosition=p;t.localRotation=Quaternion.Euler(angles);
            t.localScale=new(size.x,size.y,1);
            var r=g.GetComponent<Renderer>();
            r.sharedMaterial=ink;
            r.shadowCastingMode=ShadowCastingMode.Off;
            return t;
        }

        void Traces(Chamber01 logic)
        {
            AgeEquipment(logic.low.gameObject);
            AgeEquipment(logic.high.gameObject);
            AgeEquipment(logic.cube.gameObject);
            var history=Obj("01 | Traces",room,Vector3.zero).transform;
            var run=Finish("Seepage",FinishMap("Runoff",512,256,m=>m.Seep()),null,true);
            var scuff=Finish("Slide",FinishMap("Drag",512,256,m=>m.Scuff()),null,true);
            // Drips originate at conduits. Worn tracks mark the route of earlier loads.
            foreach(int side in new[]{-1,1})
            {
                foreach(int z in new[]{-11,-5,1,7})
                    Print(history,"Residue",new(8.84f*side,8.02f,z+.1f),new(4.1f,2.51f),new(0,90*side,0),run);
                foreach(float x in new[]{3.15f,6.8f})
                    Print(history,"Seal",new(side*x,side<0?1.03f:4.06f,-1.11f),new(2.1f,1.42f),Vector3.zero,run);
                float h=side<0?2:5;
                Print(history,"Valve stain",new(side*4.3f,h+.01f,.74f),new(2.73f,1.13f),new(90,0,0),scuff);
                Print(history,"Footfall",new(side*4.3f,.016f,side<0?-5.19f:-11.43f),new(2.75f,1.08f),new(90,0,0),scuff);
                Print(history,"Runoff",new(side*7.15f,h+2.36f,3.969f),new(2.43f,1),Vector3.zero,run);
            }
            Print(history,"Cradle scuffs",new(.1f,.016f,-11.16f),new(2.38f,.8f),new(90,0,0),scuff);
            var hidden=Finish("Under_load",FinishMap("Graphite",512,128,m=>m.Pencil()),null,true);
            Print(history,"Under the container",new(-.31f,.024f,-12.56f),new(.78f,.195f),new(90,4,0),hidden);

            // The service hatch faces the hall. It is easy to miss on the first visit.
            var plate=Obj("Service history",history,new(-4.43f,1.59f,-14.65f)).transform;
            plate.localRotation=Quaternion.Euler(0,180,0);
            Box("Inspection hatch",new(0,0,-.06f),new(1.73f,1.06f,.139f),"Steel",plate,true);
            var paper=Finish("Hatch",FinishMap("Scratched",768,448,m=>m.Hatch()));
            Print(plate,"Maintenance enamel",new(0,0,-.133f),new(1.64f,.967f),Vector3.zero,paper);
            foreach(int i in new[]{-1,1})
            foreach(int j in new[]{-1,1})
                Drum("Rivet",plate,new(.767f*i,.437f*j,-.138f),.018f,.02f,"Steel",true);
            Label(plate,"Δ    /    01",new(-.496f,.342f,-.141f),.075f,new(.18f,.25f,.28f));
            Label(plate,"ОСМОТР",new(.494f,.34f,-.141f),.047f,new(.29f,.31f,.3f));
            logic.tally=Obj("Tally +1",plate,new(.449f,.048f,-.144f)).transform;
            Box("Fresh cut",Vector3.zero,new(.009f,.29f,.003f),"Ink",logic.tally).transform.localRotation=Quaternion.Euler(0,0,-58);
            logic.tally.gameObject.SetActive(false);
            logic.returnPose=Obj("Return view",history,new(-4.03f,.03f,-13.15f)).transform;
            logic.returnPose.localRotation=Quaternion.Euler(0,196,0);
            Glow(new(-4.9f,2.86f,-13),"Lamp",3.7f,5);
        }

        sealed class InkMap
        {
            readonly int w,h;
            public readonly Color32[] pixels;
            readonly System.Random random=new(10579);
            float R()=>(float)random.NextDouble();
            static float N(float x,float y)=>Mathf.PerlinNoise(x+95,y+19);
            public InkMap(int width,int height)
            {
                w=width;h=height;pixels=new Color32[w*h];
            }
            int Index(int x,int y)=>x+(h-1-y)*w;
            void Stroke(Color ink,float radius,params float[] pts)
            {
                for(int k=2;k<pts.Length;k+=2)
                {
                    float x=pts[k-2],y=pts[k-1],dx=pts[k]-x,dy=pts[k+1]-y;
                    int steps=Mathf.Max(1,Mathf.CeilToInt(Mathf.Sqrt(dx*dx+dy*dy)));
                    for(int i=0;i<=steps;i++)
                    {
                        float t=(float)i/steps;
                        float u=x+dx*t,v=y+dy*t;
                        float r=radius*(.73f+.51f*N(u*.12f,v*.12f));
                        int extent=Mathf.CeilToInt(r);
                        for(int a=(int)u-extent;a<=(int)u+extent;a++)
                        for(int b=(int)v-extent;b<=(int)v+extent;b++)
                        {
                            if(a<0||a>=w||b<0||b>=h)continue;
                            if((a-u)*(a-u)+(b-v)*(b-v)>r*r || R()<.12f)continue;
                            var idx=Index(a,b);
                            pixels[idx]=Color.Lerp(pixels[idx],ink,.35f+.65f*R());
                        }
                    }
                }
            }

            public void Weather(bool metal)
            {
                for(int y=0;y<h;y++)
                for(int x=0;x<w;x++)
                {
                    float f=N(x*.027f,y*.031f);
                    float dirt=Mathf.Max(0,(N(x*.102f,y*.019f)-.46f)*2)*f;
                    float v=Mathf.Clamp01(.99f+.16f*(f-.5f)-.19f*dirt-(metal?.116f:.074f)*R());
                    pixels[Index(x,y)]=new Color(v,v-.02f*dirt,v-.055f*dirt,1);
                }
                for(int i=0;i<(metal?460:110);i++)
                {
                    float x=w*R(),y=h*R(),l=R()*R()*62;
                    float v=i%3==0?.46f:1;
                    Stroke(new(v,v,v,1),.6f,x,y,x+l,y+(R()-.5f)*l);
                }
            }
            public void Seep()
            {
                for(int y=0;y<h;y++)
                for(int x=0;x<w;x++)
                {
                    float t=(float)y/h;
                    float wet=N(x*.053f,y*.012f)*Mathf.Pow(N(x*.3f,y*.009f),2);
                    float a=(.22f+wet*2f)*(1-t)*(1-t)*(.56f+.57f*R())*Mathf.Sin(Mathf.PI*x/w);
                    pixels[Index(x,y)]=new Color(.155f,.103f,.072f,a);
                }
            }
            public void Scuff()
            {
                for(int i=0;i<420;i++)
                {
                    float x=(R()+R())*w*.5f,y=48+(h-125)*R();
                    Stroke(i%3==0?new Color(.74f,.72f,.67f,.2f):new Color(.065f,.07f,.08f,.39f),R()*2+.48f,x,y,x+R()*14-7,y+R()*65);
                }
            }

            // Uneven hand-cut capitals. Each retraced stroke picks up a little more paint.
            static readonly Dictionary<char,float[][]> shapes=new()
            {
                ['М']=new float[][]{new float[]{0,10,1,0,3,6,7,0,6,10}},
                ['О']=new float[][]{new float[]{4,0,1,1,0,6,1,10,4,10,6,7,6,2,4,0,3,0}},
                ['Й']=new float[][]{new float[]{1,0,0,10,6,0,5,10},new float[]{2,-3,3,-2,6,-3}},
                ['П']=new float[][]{new float[]{0,10,1,0,6,0,5,10}},
                ['Ч']=new float[][]{new float[]{1,0,0,4,2,5,5,4},new float[]{6,0,5,10}},
                ['Е']=new float[][]{new float[]{6,0,1,0,0,10,5,10},new float[]{1,5,4,5}},
                ['Р']=new float[][]{new float[]{0,10,1,0,5,0,6,3,4,5,1,5}},
                ['К']=new float[][]{new float[]{1,0,0,10},new float[]{6,0,1,5,6,10}},
                ['?']=new float[][]{new float[]{0,2,2,0,5,0,6,2,5,4,3,5,2,7},new float[]{2,10,2,10.5f}},
                ['Я']=new float[][]{new float[]{5,10,6,0,2,0,0,3,1,5,5,5},new float[]{4,5,0,10}},
                ['Т']=new float[][]{new float[]{0,0,7,0},new float[]{4,0,3,10}},
                ['Ь']=new float[][]{new float[]{1,0,0,10,4,10,6,8,5,5,1,5}},
                ['0']=new float[][]{new float[]{4,0,1,3,0,8,2,10,5,8,6,2,4,0}},
                ['1']=new float[][]{new float[]{0,3,5,0,4,10}},
            };
            void Write(string note,float x,float y,float scale,Color ink)
            {
                foreach(char c in note)
                {
                    if(c==' '){x+=5*scale;continue;}
                    float dy=(R()-.5f)*scale*1.5f;
                    foreach(var path in shapes[c])
                    {
                        float[] pts=new float[path.Length];
                        for(int i=0;i<pts.Length;i+=2)
                        {
                            pts[i]=x+scale*(path[i]+R()*.38f-path[i+1]*.078f);
                            pts[i+1]=y+dy+scale*(path[i+1]+R()*.42f);
                        }
                        Stroke(ink,scale*.36f,pts);
                    }
                    x+=scale*(7.8f+R()*.67f);
                    y-=scale*.14f;
                }
            }
            public void Pencil()
            {
                Write("ОПЯТЬ 01",31,31,7.2f,new(.88f,.84f,.73f,.75f));
                Stroke(new(.92f,.87f,.79f,.58f),1.4f,329,111,478,97);
            }
            public void Hatch()
            {
                for(int y=0;y<h;y++)
                for(int x=0;x<w;x++)
                {
                    int dist=Math.Min(Math.Min(x,w-x),Math.Min(y,h-y));
                    float f=N(x*.021f,y*.017f);
                    float a=(.68f+.23f*f+.07f*R())*(1-.33f*N(x*.19f,y*.022f)*Mathf.Max(0,1-y/240f));
                    var c=new Color(a,a*.968f,a*.881f);
                    if(y>=102&&y<=108)c=new Color(.63f,.3f,.112f);
                    if(dist<(5+9*R())*N(x*.2f,y*.26f) || R()<.002f)c=new Color(.32f,.242f,.162f);
                    pixels[Index(x,y)]=c;
                }
                for(int i=0;i<8;i++)
                {
                    float x=62+i*9;
                    Stroke(new(.21f,.2f,.18f),i%3==0?2.7f:1.1f,x,383,x,406);
                }
                for(int j=0;j<4;j++)
                {
                    var ink=new Color(.19f+.04f*j,.18f+.032f*j,.15f+.031f*j);
                    float x=111+j*149;
                    for(int i=0;i<4;i++)
                    {
                        float u=x+i*29;
                        Stroke(ink,2.5f,u+R()*14,145+20*R(),u+3,191,u-5*R(),248+R()*13);
                        Stroke(new(.96f,.91f,.81f),1.2f,u+7,191,u+1,244);
                    }
                    if(j<3)Stroke(ink,2.6f,x-14,247,x+34,209,x+110,165);
                }
                Write("МОЙ ПОЧЕРК?",194,328,5.3f,new(.25f,.208f,.17f));
                for(int i=0;i<660;i++)
                {
                    float x=R()*w,y=R()*h;
                    Stroke(new(.9f,.86f,.81f),.85f,x,y,x+R()*R()*52,y-R()*9);
                }
            }
        }
    }
}
