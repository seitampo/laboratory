using System;
using UnityEngine;
using UnityEditor;

namespace Lab.Editor
{
    public sealed partial class Chamber01Builder
    {
        const string MenuArt=Root+"Art/Menu/";

        Texture2D MenuTexture(string name,int w,int h,Func<int,int,Color> sample)
        {
            var path=MenuArt+name+".asset";
            var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if(tex)return tex;
            tex=new Texture2D(w,h,TextureFormat.RGBA32,true){wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear};
            var pixels=new Color32[w*h];
            for(int y=0;y<h;y++)
                for(int x=0;x<w;x++)pixels[x+y*w]=sample(x,y);
            tex.SetPixels32(pixels);
            tex.Apply();
            AssetDatabase.CreateAsset(tex,path);
            return tex;
        }

        // A cut-corner wordmark with a common cap height and an open triangular counter.
        Texture2D LaboratoryMark()
        {
            const int height=100,scale=2;
            const string text="LABORATORY";
            int offset=0;
            const int width=1114;
            var mask=new bool[width*height*scale*scale];
            void Poly(bool ink,params int[] pts)
            {
                int min=100,max=0;
                for(int j=0;j<pts.Length;j+=2){min=Math.Min(min,pts[j]);max=Math.Max(max,pts[j]);}
                for(int y=0;y<height*scale;y++)
                for(int x=min*scale;x<max*scale;x++)
                {
                    float px=(x+.5f)/scale,py=(y+.5f)/scale;
                    bool inside=false;
                    for(int a=0,b=pts.Length-2;a<pts.Length;b=a,a+=2)
                    {
                        if((pts[a+1]>py)!=(pts[b+1]>py) &&
                            px<pts[a]+(py-pts[a+1])*(pts[b]-pts[a])/(pts[b+1]-pts[a+1]))inside=!inside;
                    }
                    if(inside)mask[(height*scale-1-y)*width*scale+offset*scale+x]=ink;
                }
            }
            foreach(char c in text)
            {
                switch(c)
                {
                    case 'L':
                        Poly(true,0,0,18,0,18,84,74,84,74,100,0,100);offset+=78;break;
                    case 'A':
                        Poly(true,0,100,39,0,60,0,100,100,80,100,72,79,27,79,19,100);
                        Poly(false,33,63,49,20,66,63);offset+=108;break;
                    case 'B':
                        Poly(true,0,0,69,0,82,13,82,40,74,48,85,59,85,87,72,100,0,100);
                        Poly(false,18,16,60,16,64,20,64,38,60,42,18,42);
                        Poly(false,18,57,62,57,67,62,67,80,63,84,18,84);offset+=98;break;
                    case 'O':
                        Poly(true,0,15,15,0,74,0,89,15,89,85,74,100,15,100,0,85);
                        Poly(false,18,22,24,16,65,16,71,22,71,78,65,84,24,84,18,78);offset+=102;break;
                    case 'R':
                        Poly(true,0,0,70,0,84,14,84,52,71,65,62,65,89,100,66,100,40,65,18,65,18,100,0,100);
                        Poly(false,18,16,61,16,66,21,66,44,61,49,18,49);offset+=96;break;
                    case 'T':
                        Poly(true,0,0,88,0,88,16,53,16,53,100,35,100,35,16,0,16);offset+=95;break;
                    case 'Y':
                        Poly(true,0,0,22,0,49,43,77,0,98,0,58,61,58,100,40,100,40,61);offset+=113;break;
                }
            }
            int delta=offset;
            // The symbol uses the same stroke as the diagonals in the logotype.
            Poly(true,0,100,50,0,68,0,118,100);
            Poly(false,28,83,59,21,90,83);
            return MenuTexture("Laboratory",width*scale,height*scale,(x,y)=>
            {
                var c=x>=delta*scale?new Color(.3f,.906f,1):new Color(.939f,.967f,.971f);
                c.a=mask[x+y*width*scale]?1:0;
                return c;
            });
        }
    }
}
