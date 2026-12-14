using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.Linq;

public static class BuildLegionary
{
    const string Dir="Assets/LegionaryLocal/";
    const string Scene=Dir+"DrownedLegionary.unity";
    static T Asset<T>(string file) where T: Object => AssetDatabase.LoadAssetAtPath<T>(Dir+(file.EndsWith(".anim")?"Shared/Animations/WeaponShieldRig/":file.EndsWith(".mat")?"Characters/DrownedLegionary/Materials/":"Characters/DrownedLegionary/")+file);
    public static void Build()
    {
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        var go=(GameObject)PrefabUtility.InstantiatePrefab(Asset<GameObject>("Rig.prefab"));
        PrefabUtility.UnpackPrefabInstance(go,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);
        go.name="Drowned Legionary";
        var skin=go.GetComponent<SkinnedMeshRenderer>();
        if(!skin.sharedMesh || skin.bones.Length!=80 || skin.bones.Any(b=>!b))throw new System.Exception("Incomplete skin");
        skin.rootBone=go.transform.Find("C_Root_Jnt");
        skin.updateWhenOffscreen=true;
        var mat=Asset<Material>("Legionary.mat");
        if(!mat){
            mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));
            Texture2D Map(string id)=>AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/skeleton/Textures/76_Skeleton_"+id+".png");
            mat.SetTexture("_BaseMap",Map("Albedo"));
            mat.SetTexture("_BumpMap",Map("Normal"));
            mat.EnableKeyword("_NORMALMAP");
            mat.SetFloat("_Smoothness",.31f);
            mat.SetFloat("_Cull",0);
            mat.color=new Color(.69f,.76f,.79f);
            AssetDatabase.CreateAsset(mat,Dir+"Characters/DrownedLegionary/Materials/Legionary.mat");
        }
        skin.sharedMaterial=mat;
        var ac=Asset<AnimatorController>("Legionary.controller");
        if(!ac){
            ac=AnimatorController.CreateAnimatorControllerAtPath(Dir+"Characters/DrownedLegionary/Legionary.controller");
            foreach(string name in LegionaryPreview.Actions) ac.AddMotion(Asset<AnimationClip>(name+".anim"));
        }
        var a=go.GetComponent<Animator>();
        a.runtimeAnimatorController=ac;
        a.applyRootMotion=false;
        a.cullingMode=AnimatorCullingMode.AlwaysAnimate;
        go.AddComponent<LegionaryPreview>().actor=a;
        var cam=new GameObject("Preview camera").AddComponent<Camera>();
        cam.tag="MainCamera";
        cam.clearFlags=CameraClearFlags.SolidColor;
        cam.backgroundColor=new Color(.055f,.088f,.13f);
        cam.transform.position=new Vector3(1.7f,1.52f,4.35f);
        cam.transform.LookAt(new Vector3(0,.88f,0));
        cam.fieldOfView=33;
        void Sun(float x,float y,float strength,Color tint){
            var light=new GameObject("Studio light").AddComponent<Light>();
            light.type=LightType.Directional;
            light.transform.rotation=Quaternion.Euler(x,y,0);
            light.intensity=strength;
            light.color=tint;
        }
        Sun(32,210,1.65f,new Color(1,.9f,.77f));
        Sun(24,-28,1.9f,new Color(.35f,.86f,1));
        var floor=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        floor.transform.localScale=new Vector3(5f,.09f,5f);
        floor.transform.position=Vector3.down*.09f;
        floor.GetComponent<Renderer>().sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/_Game/Materials/IlMec/Endura/Slate.mat");
        AssetDatabase.SaveAssets();
        if(!EditorSceneManager.SaveScene(scene,Scene))throw new System.Exception("Save failed");
        EnduraFX.Install();
    }

    public static void Verify()
    {
        EditorSceneManager.OpenScene(Scene);
        var a=GameObject.Find("Drowned Legionary").GetComponent<Animator>();
        var skin=a.GetComponent<SkinnedMeshRenderer>();
        var mesh=new Mesh();

        a.Rebind();
        a.Update(0);
        foreach(var name in LegionaryPreview.Actions)
        {
            var c=Asset<AnimationClip>(name+".anim");
            float motion=0;
            Vector3[] first=null;
            var bounds=new Bounds(Vector3.up,Vector3.zero);
            for(int i=0;i<=30;i++){
                a.Play("Base Layer."+name,0,i/30f);
                a.Update(0);
                skin.BakeMesh(mesh);
                var verts=mesh.vertices;
                if(first==null) first=verts;
                for(int j=0;j<verts.Length;j++)motion=Mathf.Max(motion,Vector3.Distance(first[j],verts[j]));
                bounds.Encapsulate(mesh.bounds);
            }
            Debug.Log("LEGION "+name+" "+c.length+" motion="+motion+" "+bounds);
            if(!float.IsFinite(motion)||motion<.001f||bounds.size.magnitude>10)throw new System.Exception(name+" invalid motion");
        }

        Object.DestroyImmediate(mesh);
    }
}


