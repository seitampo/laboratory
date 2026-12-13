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
            var again=Finish("Chalk",FinishMap("Again",448,144,m=>m.Message("СНОВА",new(.88f,.85f,.73f,.8f))),null,true);
            Print(history,"Under the container",new(-.31f,.014f,-12.53f),new(.695f,.224f),new(90,5,0),again);
            var flee=Finish("RedOxide",FinishMap("Flee",448,240,m=>m.Message("БЕГИ",new(.32f,.085f,.045f,.76f),"ОТСЮДА")),null,true);
            Print(history,"Faded warning",new(-8.942f,1.27f,-8.17f),new(1.09f,.59f),new(0,-90,5),flee);
            var doubt=Finish("Dust",FinishMap("Doubt",448,128,m=>m.Message("НЕ ВЕРЬ",new(.8f,.81f,.75f,.64f))),null,true);
            Print(history,"Behind the landing",new(2.017f,1.09f,.24f),new(1.08f,.31f),new(0,90,-4),doubt);

            // Marks sit on the existing wall panel, with no backing or new collision surface.
            var wall=Obj("Old cuts",history,new(-4,1.57f,-18.942f)).transform;
            wall.localRotation=Quaternion.Euler(0,180,0);
            var cuts=Finish("CutMarks",FinishMap("Cycles",768,384,m=>m.Cycles()),null,true);
            Print(wall,"Not the first time",Vector3.zero,new(1.55f,.775f),Vector3.zero,cuts);
            logic.tally=Obj("Tally +1",wall,new(.435f,.094f,-.008f)).transform;
            Box("Fresh cut",Vector3.zero,new(.008f,.293f,.003f),"Ink",logic.tally).transform.localRotation=Quaternion.Euler(0,0,-56);
            logic.tally.gameObject.SetActive(false);
            logic.returnPose=Obj("Return view",history,new(-3.48f,.03f,-17.55f)).transform;
            logic.returnPose.localRotation=Quaternion.Euler(0,200,0);
            Glow(new(-4.36f,2.54f,-17.03f),"Lamp",2.24f,4.35f);
            DiscardedForms(history);
            HistoryMarks(1);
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

            public void Frozen()
            {
                for(int y=0;y<h;y++)for(int x=0;x<w;x++){
                    float r=N(x*.014f,y*.009f);
                    float cloudy=Mathf.Clamp01(1.4f*r+.38f*N(x*.054f,y*.022f)-.61f);
                    float edge=1-Mathf.Clamp01(Mathf.Min(x,w-x)/69f);
                    float frost=edge*(.61f+.35f*N(x*.12f,y*.1f));
                    var color=Color.Lerp(new(.17f,.41f,.55f),new(.64f,.87f,.98f),cloudy);
                    pixels[Index(x,y)]=Color.Lerp(color,Color.white,frost+.14f*R());
                }
                for(int i=0;i<1050;i++){
                    float x=R()*w,y=R()*h;
                    Stroke(new(.87f,.98f,1,.66f),.22f+R()*.75f,x,y,x-1,y+R()*R()*29);
                }
                for(int i=0;i<24;i++){
                    float x=i%2==0?0:w,y=R()*h;
                    float a=(i%2==0?1:-1)*(7+R()*15),b=(R()-.5f)*35;
                    for(int j=0;j<4+i%9;j++){
                        float u=x+a+R()*10-5,v=y+b+R()*21-10;
                        Stroke(new(.15f,.33f,.52f),1.45f,x,y+1,u,v+1);
                        Stroke(new(.92f,1,1),1.13f,x,y,u,v);
                        if(R()<.36f)Stroke(new(.67f,.89f,1),.79f,u,v,u+a*.55f,v-b,u+a*1.8f,v-b*2.15f);
                        x=u;y=v;
                    }
                }
            }
            public void Syrup()
            {
                for(int y=0;y<h;y++)for(int x=0;x<w;x++){
                    float curl=N(x*.021f,y*.006f);
                    float a=N(x*.045f+curl*2,y*.003f);
                    var c=Color.Lerp(new(.52f,.165f,.018f),new(1,.71f,.22f),Mathf.Clamp01(a*1.45f-.23f));
                    float rim=Mathf.Pow(Mathf.Clamp01(1-Mathf.Abs(a-.66f)*21),3);
                    pixels[Index(x,y)]=Color.Lerp(c,new(1,.92f,.64f),rim*.72f);
                }
                for(int i=0;i<430;i++){
                    float x=R()*w,y=R()*h,r=.7f+R()*R()*4;
                    Stroke(new(.67f,.3f,.04f),r,x,y,x+1,y+2);
                    Stroke(new(1,.92f,.55f),r*.52f,x,y-r*.45f,x+1,y-r*.54f);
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
                ['Я']=new float[][]{new float[]{6,10,6,0,2,0,0,3,2,5,6,5},new float[]{4,5,0,10}},
                ['Л']=new float[][]{new float[]{0,10,2,8,3,0,6,0,6,10}},
                ['А']=new float[][]{new float[]{0,10,4,0,6,10},new float[]{1,6,5,6}},
                ['Б']=new float[][]{new float[]{6,0,1,0,0,10,4,10,6,8,5,5,1,5}},
                ['В']=new float[][]{new float[]{0,10,1,0,5,0,6,2,4,5,1,5,5,5,6,8,4,10,0,10}},
                ['Г']=new float[][]{new float[]{0,10,1,0,6,0}},
                ['Д']=new float[][]{new float[]{0,10,2,7,3,0,6,0,5,10},new float[]{-1,12,-1,10,7,10,7,12}},
                ['Е']=new float[][]{new float[]{6,0,1,0,0,10,5,10},new float[]{1,5,4,5}},
                ['З']=new float[][]{new float[]{0,2,2,0,5,0,6,2,4,5,2,5,5,6,5,9,2,10,0,9}},
                ['И']=new float[][]{new float[]{1,0,0,10,6,0,5,10}},
                ['Й']=new float[][]{new float[]{1,0,0,10,6,0,5,10},new float[]{2,-3,3,-2,6,-3}},
                ['Н']=new float[][]{new float[]{1,0,0,10},new float[]{0,5,6,5},new float[]{6,0,5,10}},
                ['О']=new float[][]{new float[]{4,0,1,1,0,6,1,10,4,10,6,7,6,2,4,0,3,0}},
                ['П']=new float[][]{new float[]{0,10,1,0,6,0,5,10}},
                ['Р']=new float[][]{new float[]{0,10,1,0,5,0,6,3,4,5,1,5}},
                ['С']=new float[][]{new float[]{6,1,4,0,1,2,0,7,1,10,4,10,6,8}},
                ['Т']=new float[][]{new float[]{0,0,7,0},new float[]{4,0,3,10}},
                ['У']=new float[][]{new float[]{0,0,3,6,6,0,1,10,0,10}},
                ['Ь']=new float[][]{new float[]{1,0,0,10,4,10,6,8,5,5,1,5}},
                ['Ы']=new float[][]{new float[]{1,0,0,10,3,10,4,8,3,5,1,5},new float[]{7,0,6,10}},
                ['Ю']=new float[][]{new float[]{1,0,0,10},new float[]{0,5,3,5},new float[]{5,0,3,3,2,8,4,10,6,9,7,2,5,0}},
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
            public void Message(string line,Color ink,string second=null)
            {
                float y=second==null?28:26;
                float size=Mathf.Min(9.4f,(w-44)/(8.17f*Mathf.Max(line.Length,second?.Length??0)));
                Write(line,(w-line.Length*size*8.17f)*.5f,y,size,ink);
                if(second!=null)Write(second,20,y+110,size,ink);
                Erode();
            }

            void Erode()
            {
                for(int y=0;y<h;y++)
                for(int x=0;x<w;x++)
                {
                    int i=Index(x,y);
                    if(pixels[i].a==0)continue;
                    var c=pixels[i];
                    float wear=R()<.04f?0:Mathf.Clamp01(.38f+.55f*N(x*.1f,y*.06f)+.42f*R());
                    c.a=(byte)(c.a*wear);
                    pixels[i]=c;
                }
            }

            public void Cycles()
            {
                for(int j=0;j<4;j++)
                {
                    var ink=new Color(.12f,.1f,.08f,.55f+j*.10f);
                    float x=111+j*149;
                    for(int i=0;i<4;i++)
                    {
                        float u=x+i*29;
                        Stroke(ink,2.85f,u+R()*14,86+20*R(),u+3,134,u-5*R(),188+R()*13);
                        Stroke(new(.93f,.87f,.73f,.46f),1.16f,u+7,122,u+1,184);
                    }
                    if(j<3)Stroke(ink,3.1f,x-14,184,x+34,148,x+110,102);
                }
                Write("НЕ В ПЕРВЫЙ РАЗ",56,261,5.75f,new(.16f,.115f,.086f,.8f));
                Erode();
            }

            public void Form()
            {
                for(int y=0;y<h;y++)
                for(int x=0;x<w;x++)
                {
                    float wear=.67f+.18f*N(x*.05f,y*.027f)+.09f*R();
                    var c=new Color(wear,wear*.96f,wear*.82f);
                    bool margin=x>13 && x<w-14;
                    if(margin && y>22 && y<29)c=new(.54f,.24f,.108f);
                    if(margin && y>42 && y<h-24 && (y%14==0 || x==43 || x==14 || x==w-15))c=new(.29f,.35f,.365f);
                    if(x>18 && x<36 && y%14>4 && y%14<9 && y>43 && y<h-24 && R()>.3f)c=new(.31f,.32f,.32f);
                    if(y>48 && y<154 && x>48 && x<57+y%3*8)c=new(.31f,.41f,.38f);
                    pixels[Index(x,y)]=c;
                }
            }
        }
    }
}
