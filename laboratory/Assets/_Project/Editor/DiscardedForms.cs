using System.Collections.Generic;
using UnityEngine;

namespace Lab.Editor
{
    public sealed partial class Chamber01Builder
    {
        void DiscardedForms(Transform history)
        {
            var waste=Obj("Abandoned paperwork",history,Vector3.zero).transform;
            var form=Finish("LaboratoryForm",FinishMap("PaperGrid",160,224,m=>m.Form()));
            var scrap=Mat("Pulp","BDB7A2");
            var rand=new System.Random(3906);
            float Rand()=>(float)rand.NextDouble();
            var variants=new GameObject[4];
            for(int v=0;v<4;v++)
            {
                var vertices=new List<Vector3>();
                var index=new List<int>();
                var coords=new List<Vector2>();
                const int columns=6,rows=7;
                for(int j=0;j<rows;j++)
                for(int i=0;i<columns;i++)
                {
                    float u=i/(columns-1f),t=j/(rows-1f);
                    float edge=i==0||i==columns-1?Rand()*.009f:0;
                    float lift=.0025f+Rand()*.0016f+edge;
                    if(v==0)lift+=Mathf.Max(0,t+u-1.58f)*.113f;
                    if(v==1)lift+=Mathf.Abs(u-.4f)*.025f+Mathf.Max(0,.42f-t)*.048f;
                    if(v==2)lift+=.037f*Rand()+Mathf.Abs(t-.6f)*.032f;
                    if(v==3)lift+=.018f*Mathf.Abs(u-.6f)+.01f*Rand();
                    float x=(u-.5f)*(v<2 ? .217f:.147f);
                    float z=(t-.5f)*(v<2 ? .301f:v==2 ? .154f:.067f);
                    if(v==2){x+=Rand()*.021f;z+=Rand()*.018f;}
                    vertices.Add(new(x,lift,z));
                    coords.Add(new(u,t));
                    if(i==columns-1||j==rows-1)continue;
                    int a=j*columns+i;
                    index.AddRange(new[]{a,a+columns,a+1,a+1,a+columns,a+columns+1});
                }
                variants[v]=BakedMesh("Paper",waste,"Fold_"+v,vertices,index,coords,v<2?form:scrap);
            }

            // A few sheltered pockets of debris, away from the walkable line.
            int[] uses=new int[variants.Length];
            void Page(int v,float x,float z,float yaw,float scale=1,float y=0)
            {
                var item=uses[v]++==0?variants[v]:UnityEngine.Object.Instantiate(variants[v],waste);
                item.name=v<2?"Test record":"Offcut";
                item.transform.localPosition=new(x,.004f+y,z);
                item.transform.localRotation=Quaternion.Euler(0,yaw,0);
                item.transform.localScale=Vector3.one*scale;
            }
            Page(0,-3.56f,-17.97f,-18); Page(1,-3.28f,-17.83f,60,.92f);
            Page(2,-4.88f,-18.54f,12,.87f); Page(3,-4.12f,-18.25f,38);
            Page(1,2.07f,-11.21f,57,1.07f); Page(2,2.42f,-10.72f,8,.96f);
            Page(3,2.29f,-11.13f,-21,.9f); Page(3,2.75f,-11.17f,8,.69f);
            Page(0,-2.36f,-5.25f,17); Page(1,-2.26f,-5.03f,-45,.97f,.016f);
            Page(2,-2.55f,-4.81f,5); Page(3,-1.86f,-5.77f,27,.88f);
            Page(0,-7.93f,-7.35f,16); Page(3,-8.13f,-7.48f,-24,.8f);
            Page(2,-8.29f,-8.54f,24,.83f); Page(2,1.81f,-.63f,42,.95f);
            Page(1,6.63f,.35f,29,.96f,5); Page(3,6.32f,.69f,-32,1,5);
            Page(0,-6.45f,2.33f,-61,.93f,2);
        }
    }
}
