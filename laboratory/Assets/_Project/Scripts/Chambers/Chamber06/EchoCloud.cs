using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;

namespace Lab
{
    // Each pulse reuses one mesh. Vertex data stores arrival time and radius.
    public sealed class EchoCloud : MonoBehaviour
    {
        public Material echo;
        readonly List<Vector3> vertices=new(64000);
        readonly List<Color32> colors=new(64000);
        readonly List<Vector4> data=new(64000);
        readonly List<int> triangles=new(96000);
        readonly Queue<(Mesh mesh, float expiry)> batches=new();
        readonly Vector2[] corners={new(-1,-1),new(-1,1),new(1,1),new(1,-1)};
        public void Clear(){
            while(batches.Count>0)Destroy(batches.Dequeue().mesh);
            foreach(Transform part in transform)Destroy(part.gameObject);
        }
        void OnDestroy(){while(batches.Count>0)Destroy(batches.Dequeue().mesh);}
        public void Begin(){
            vertices.Clear();colors.Clear();data.Clear();triangles.Clear();
        }
        public void Add(Vector3 at,Color32 color,float arrival,float radius){
            int k=vertices.Count;
            foreach(var corner in corners){
                vertices.Add(at);colors.Add(color);data.Add(new(corner.x,corner.y,arrival,radius));
            }
            triangles.Add(k);triangles.Add(k+1);triangles.Add(k+2);
            triangles.Add(k);triangles.Add(k+2);triangles.Add(k+3);
        }
        public void Send(){
            Mesh mesh;
            if(batches.Count>0&&batches.Peek().expiry<=Time.time){
                mesh=batches.Dequeue().mesh;mesh.Clear();
            }else{
                mesh=new Mesh{name="Echo samples",indexFormat=IndexFormat.UInt32};mesh.MarkDynamic();
                var batch=new GameObject("Pulse");
                batch.transform.SetParent(transform,false);
                batch.AddComponent<MeshFilter>().sharedMesh=mesh;
                var r=batch.AddComponent<MeshRenderer>();r.sharedMaterial=echo;
                r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;
                r.lightProbeUsage=LightProbeUsage.Off;r.reflectionProbeUsage=ReflectionProbeUsage.Off;
            }
            mesh.SetVertices(vertices);mesh.SetColors(colors);mesh.SetUVs(0,data);mesh.SetTriangles(triangles,0);
            batches.Enqueue((mesh,Time.time+6.65f));
        }
    }
}
