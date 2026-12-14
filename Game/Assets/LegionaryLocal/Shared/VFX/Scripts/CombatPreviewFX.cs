using UnityEngine;
using System.Collections.Generic;

// Transient world-space quads. Rig and clip timing belong to the caller.
[DefaultExecutionOrder(100)]
public sealed class CombatPreviewFX : MonoBehaviour
{
    public Camera view;
    public Material flare, streak, chain, frost, broken, ribbon;
    public Transform chest, tip;
    readonly List<Vector3> pos=new();
    readonly List<Color> colors=new();
    readonly List<Vector2> uv=new();
    readonly List<int> indices=new();
    readonly List<Vector3> path=new();
    readonly List<float> times=new();
    readonly Mesh[] meshes=new Mesh[6];
    int batch;
    float start=-10, impact=-10;
    string mode;
    Vector3 origin;
    Color tint;
    bool sweeping;
    static readonly Color Sea=new(.09f,.95f,.77f);
    static readonly Color Gold=new(1,.51f,.12f);
    void Awake()
    {
        for(int i=0;i<meshes.Length;i++){ meshes[i]=new Mesh{name="FX "+i};meshes[i].MarkDynamic(); }
    }
    void OnDestroy(){foreach(var mesh in meshes) if(mesh) Destroy(mesh);}
    public void Begin(string action)
    {
        mode=action;start=Time.time; impact=-10;sweeping=false;path.Clear();times.Clear();
        if(action=="Hit" || action=="Ice" || action=="Defense") Burst(chest.position+Vector3.up*.08f);
    }
    public void Trail(bool active) => sweeping=active;
    public void Burst(Vector3 at)
    {
        origin=at; impact=Time.time;
        tint=mode switch { "Critical"=>Gold,"Ice"=>new Color(.25f,.66f,1),"Defense"=>new Color(1,.26f,.09f), "Hit"=>Gold,_=>Sea };
    }
    void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color col)
    {
        int n=pos.Count;
        pos.Add(a);pos.Add(b);pos.Add(c);pos.Add(d);
        uv.Add(Vector2.zero);uv.Add(Vector2.right);uv.Add(Vector2.one);uv.Add(Vector2.up);
        for(int i=0;i<4;i++) colors.Add(col);
        indices.Add(n);indices.Add(n+1);indices.Add(n+2);indices.Add(n);indices.Add(n+2);indices.Add(n+3);
    }
    void Sprite(Vector3 center,float w,float h,float angle,Color color)
    {
        var q=view.transform.rotation*Quaternion.AngleAxis(angle,Vector3.forward);
        var x=q*Vector3.right*w*.5f;var y=q*Vector3.up*h*.5f;
        Quad(center-x-y,center+x-y,center+x+y,center-x+y,color);
    }
    void Flush(Material mat)
    {
        if(pos.Count==0)return;
        var m=meshes[batch++];m.Clear();m.SetVertices(pos);m.SetUVs(0,uv);m.SetColors(colors);m.SetTriangles(indices,0);
        Graphics.DrawMesh(m,Matrix4x4.identity,mat,0,view,0,null,false,false,false);
        pos.Clear();uv.Clear();indices.Clear();colors.Clear();
    }
    void LateUpdate()
    {
        batch=0;
        float age=Time.time-start, dt=Time.time-impact;
        Vector3 toward=-view.transform.forward;
        if(sweeping){path.Add(tip.position);times.Add(Time.time);}
        while(times.Count>0 && Time.time-times[0]>.165f){times.RemoveAt(0);path.RemoveAt(0);}
        Vector3 prev=Vector3.zero;
        for(int j=1;j<path.Count;j++)
        {
            Vector3 x=path[j-1],y=path[j];
            float u=(j-1f)/(path.Count-1), v=j/(path.Count-1f);
            var left=Vector3.Cross(y-x,toward).normalized*(mode=="Critical"?.092f:.067f)*Mathf.Sqrt(v);
            Color c=mode=="Critical"?Gold:Sea;c.a=.8f*(1-(Time.time-times[j])/.165f);
            int k=uv.Count;
            Quad(x-prev,y-left,y+left,x+prev,c);
            uv[k]=new Vector2(u,0);uv[k+1]=new Vector2(v,0);
            uv[k+2]=new Vector2(v,1);uv[k+3]=new Vector2(u,1);
            prev=left;
        }
        Flush(ribbon);
        if(dt>=0 && dt<.49f)
        {
            float t=dt/.49f;
            Vector3 hit=origin+toward*.24f;
            var col=tint;col.a=1-t;
            float size=mode=="Critical"?1.5f:.91f;
            Sprite(hit,size,size,15,col);
            for(int i=0;i<17;i++)
            {
                float angle=i*137.5f;
                var dir=view.transform.rotation*Quaternion.AngleAxis(angle,Vector3.forward)*Vector3.right;
                var p=hit+dir*(.05f+Mathf.Sqrt(t)*(.14f+i%6*.08f)*size)-Vector3.up*t*t*.26f;
                Sprite(p,.12f*(1-t),.047f,angle,col);
            }
            Flush(flare);
            if(t<.68f){
                Sprite(hit,size*1.35f,.48f,-36,col);
                if(mode=="Critical")Sprite(hit,size,.56f,60,col);
                Flush(streak);
            }
        }
        if(age>=2.4f)return;
        float fade=Mathf.Clamp01((2.4f-age)*3f);
        if(mode=="Slow")
        {
            for(int i=0;i<24;i++){
                float angle=i*Mathf.PI/12+age*.84f;
                var p=transform.position+new Vector3(Mathf.Cos(angle)*.49f,.31f+.12f*Mathf.Sin(2*angle),Mathf.Sin(angle)*.49f);
                Sprite(p,.11f,.19f,90+25*Mathf.Cos(angle),new Color(.56f,.31f,1,fade));
            }
            Flush(chain);
        }
        if(mode=="Defense")
        {
            Sprite(chest.position+toward*.4f+view.transform.right*.55f+Vector3.up*(.06f*age),.32f,.36f,0,new Color(1,.28f,.06f,fade));
            Flush(broken);
        }
        if(mode=="Freeze" || (mode=="Ice"&&age<.8f))
        {
            for(int j=0;j<9;j++){
                float ang=6.283f*j/9;
                var p=transform.position+new Vector3(Mathf.Sin(ang)*.39f,0,Mathf.Cos(ang)*.39f);
                var side=view.transform.right*.125f;
                float height=(.65f+.19f*(j%4))*Mathf.Clamp01(age*6)*fade;
                if(mode=="Ice")height*=Mathf.Clamp01(1-age/.8f);
                var peak=p+Vector3.up*height+side*Mathf.Sin(ang);
                Quad(p-side,p+side,peak,peak,new Color(.22f,.64f,1,fade));
            }
            Flush(frost);
        }
    }
}
