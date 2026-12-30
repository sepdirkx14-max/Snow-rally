using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SnowRallyRuntime : MonoBehaviour
{
    public Transform cameraTransform;
    public Text hud, overlay;
    const float RoadW=13f, Segment=42f;
    Transform car;
    readonly List<GameObject> chunks=new List<GameObject>();
    float nextZ=0, distance=0;
    bool crashed=false;
    int best=0;

    Material snow, dark, pine, red, glass, ice;
    void Start()
    {
        best=PlayerPrefs.GetInt("SnowRallyBest",0);
        snow=Mat(new Color(.83f,.91f,.97f),.15f,.05f);
        dark=Mat(new Color(.12f,.16f,.2f),.5f,.1f);
        pine=Mat(new Color(.035f,.13f,.12f),.25f,.0f);
        red=Mat(new Color(.72f,.035f,.02f),.35f,.2f);
        glass=Mat(new Color(.045f,.11f,.16f),.15f,.7f);
        ice=Mat(new Color(.45f,.68f,.78f),.12f,.8f);
        BuildCar();
        for(int i=0;i<7;i++) AddChunk(i*Segment);
        nextZ=7*Segment;
        overlay.text="";
    }
    Material Mat(Color c,float metallic,float smooth)
    {
        var m=new Material(Shader.Find("Universal Render Pipeline/Lit"));
        m.color=c; m.SetFloat("_Metallic",metallic); m.SetFloat("_Smoothness",smooth);
        return m;
    }
    GameObject Cube(string n,Vector3 pos,Vector3 scale,Material m,Transform parent=null)
    {
        var g=GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name=n; g.transform.position=pos; g.transform.localScale=scale;
        g.GetComponent<Renderer>().sharedMaterial=m;
        if(parent) g.transform.SetParent(parent,true);
        return g;
    }
    void BuildCar()
    {
        var root=new GameObject("Player Rally Car"); car=root.transform;
        car.position=new Vector3(0,.8f,6);
        Cube("Body",Vector3.zero,new Vector3(1.8f,.58f,3.55f),red,car).transform.localPosition=new Vector3(0,0,0);
        Cube("Cabin",new Vector3(0,.45f,-.15f),new Vector3(1.32f,.58f,1.65f),glass,car).transform.localPosition=new Vector3(0,.48f,-.12f);
        for(int s=-1;s<=1;s+=2) for(int z=-1;z<=1;z+=2)
        {
            var w=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            w.transform.SetParent(car,false); w.transform.localPosition=new Vector3(s*.94f,-.12f,z*1.12f);
            w.transform.localRotation=Quaternion.Euler(0,0,90); w.transform.localScale=new Vector3(.35f,.16f,.35f);
            w.GetComponent<Renderer>().sharedMaterial=dark;
        }
        var rb=root.AddComponent<Rigidbody>(); rb.isKinematic=true;
        root.AddComponent<SnowCarHit>().game=this;
    }
    void AddChunk(float z)
    {
        var holder=new GameObject("World Segment"); chunks.Add(holder);
        Cube("Snow road",new Vector3(0,-.18f,z+Segment*.5f),new Vector3(RoadW,.35f,Segment),snow,holder.transform);
        for(int s=-1;s<=1;s+=2)
        {
            Cube("Snow berm",new Vector3(s*7.7f,.4f,z+Segment*.5f),new Vector3(2.4f,1.2f,Segment),snow,holder.transform);
            for(int i=0;i<5;i++)
            {
                float tz=z+4+i*8+Random.Range(-2f,2f);
                float x=s*Random.Range(10f,16f);
                var trunk=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                trunk.transform.SetParent(holder.transform);
                trunk.transform.position=new Vector3(x,.9f,tz);
                trunk.transform.localScale=new Vector3(.28f,.9f,.28f);
                trunk.GetComponent<Renderer>().sharedMaterial=dark;
                var crown=GameObject.CreatePrimitive(PrimitiveType.Cone);
                crown.transform.SetParent(holder.transform);
                crown.transform.position=new Vector3(x,2.6f,tz);
                crown.transform.localScale=new Vector3(2.2f,3.8f,2.2f);
                crown.GetComponent<Renderer>().sharedMaterial=pine;
                var cap=GameObject.CreatePrimitive(PrimitiveType.Cone);
                cap.transform.SetParent(holder.transform);
                cap.transform.position=new Vector3(x,3.4f,tz);
                cap.transform.localScale=new Vector3(1.6f,2.7f,1.6f);
                cap.GetComponent<Renderer>().sharedMaterial=snow;
            }
        }
        for(int i=0;i<14;i++)
        {
            var flake=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            flake.transform.SetParent(holder.transform);
            flake.transform.position=new Vector3(Random.Range(-12f,12f),Random.Range(1f,9f),z+Random.Range(0,Segment));
            flake.transform.localScale=Vector3.one*Random.Range(.035f,.09f);
            flake.GetComponent<Renderer>().sharedMaterial=ice;
            Destroy(flake.GetComponent<Collider>());
        }
    }
    void Update()
    {
        if(crashed)
        {
            if(Input.GetMouseButtonDown(0)||Input.touchCount>0||Input.GetKeyDown(KeyCode.Space))
                UnityEngine.SceneManagement.SceneManager.LoadScene(0);
            return;
        }
        float steer=Input.GetAxisRaw("Horizontal");
        if(Input.touchCount>0) steer=Input.GetTouch(0).position.x<Screen.width*.5f?-1:1;
        var p=car.position;
        p.x=Mathf.Clamp(p.x+steer*9f*Time.deltaTime,-5.1f,5.1f);
        p.z+=22f*Time.deltaTime; car.position=p;
        distance+=22f*Time.deltaTime;
        int score=Mathf.FloorToInt(distance);
        best=Mathf.Max(best,score); PlayerPrefs.SetInt("SnowRallyBest",best);
        hud.text="DISTANCE  "+score+" m     BEST  "+best+" m";
        cameraTransform.position=Vector3.Lerp(cameraTransform.position,car.position+new Vector3(0,6,-9),Time.deltaTime*5);
        cameraTransform.LookAt(car.position+new Vector3(0,.5f,7));
        if(car.position.z>nextZ-30)
        {
            AddChunk(nextZ); nextZ+=Segment;
            for(int i=chunks.Count-1;i>=0;i--)
                if(chunks[i].transform.position.z < car.position.z-100)
                { Destroy(chunks[i]); chunks.RemoveAt(i); }
        }
        if(Mathf.Abs(car.position.x)>5.05f) Crash();
    }
    public void Crash()
    {
        if(crashed)return; crashed=true;
        overlay.text="CRASH\nTAP TO RESTART";
    }
}
public class SnowCarHit:MonoBehaviour
{
    public SnowRallyRuntime game;
    void OnCollisionEnter(Collision c){if(game)game.Crash();}
}
