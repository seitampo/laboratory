using UnityEngine;
namespace Lab
{
    public sealed class StickyWall : MonoBehaviour
    {
        public bool Catches(Vector3 p,Vector3 v)
        {
            return p.z+v.z*Time.fixedDeltaTime<=transform.position.z+.47f &&
                p.z>transform.position.z && Mathf.Abs(p.x-transform.position.x)<2.74f &&
                p.y>1.24f && p.y<6.22f;
        }
        public Vector3 Slide(Vector3 p,float side)
        {
            float dx=p.x-transform.position.x;
            if(Mathf.Abs(dx)>2.48f && dx*side>0)side=0;
            return new Vector3(side,Mathf.Clamp((1.42f-p.y)*2,-.59f,0),0);
        }
    }
}
