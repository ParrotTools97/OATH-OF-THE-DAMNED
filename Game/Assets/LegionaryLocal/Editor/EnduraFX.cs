using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEditor.SceneManagement;
using System.Linq;
public static class EnduraFX
{
    const string Dir="Assets/LegionaryLocal/";
    const string FX=Dir+"Shared/VFX/";
    const string Unit=Dir+"Characters/DrownedLegionary/";
    static T Asset<T>(string p) where T:Object => AssetDatabase.LoadAssetAtPath<T>(p);
    static Material Mat(string path,string shader){
        var m=Asset<Material>(path);
        if(!m){m=new Material(Shader.Find(shader));AssetDatabase.CreateAsset(m,path);}
        EditorUtility.SetDirty(m);
        return m;
    }
    static Material Effect(string label,string name,int channel,Vector4 tiling){
        var m=Mat(FX+"Materials/"+label+".mat","Endura/Spectral");
        var tex=Asset<Texture2D>(FX+"Textures/"+name+".png");
        if(!tex||m.shader==null||ShaderUtil.ShaderHasError(m.shader))throw new System.Exception(label);
        m.SetTexture("_MainTex",tex);
        m.SetTextureScale("_MainTex",new Vector2(tiling.x,tiling.y));
        m.SetTextureOffset("_MainTex",new Vector2(tiling.z,tiling.w));
        m.SetVector("_Channel",channel==0?new Vector4(1,0,0,0):new Vector4(0,1,0,0));
        return m;
    }
    static Texture2D Save(string name,Texture2D tex,bool linear){
        string path=Unit+"Textures/"+name+".png";
        System.IO.File.WriteAllBytes(path,tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);
        importer.sRGBTexture=!linear;
        importer.textureCompression=TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
        return Asset<Texture2D>(path);
    }
    static Material Weather(){
        var src=new Texture2D(2,2,TextureFormat.RGBA32,false,true);
        src.LoadImage(System.IO.File.ReadAllBytes("Assets/skeleton/Textures/76_Skeleton_Albedo.png"));
        int w=src.width,h=src.height;
        var pixels=src.GetPixels32();
        var glow=new Texture2D(w,h,TextureFormat.RGB24,false,true);
        var mask=new Texture2D(w,h,TextureFormat.RGBA32,false,true);
        var eyes=new Color32[pixels.Length];
        var metal=new Color32[pixels.Length];
        for(int i=0;i<pixels.Length;i++){
            int x=i%w,y=i/w;
            float u=(x+.5f)/w,v=(y+.5f)/h;
            Color a=pixels[i];
            float l=a.grayscale;
            float pit=Mathf.PerlinNoise(x*.21f,y*.21f);
            float spots=.65f*Mathf.PerlinNoise(x*.043f,y*.043f)+.35f*pit;
            bool face=u>.83f&&v>.755f&&v<.912f;
            bool fabric=a.b>a.r*1.45f && a.g>a.r*1.5f;
            bool iron=!face&&!fabric&&Mathf.Abs(a.r-a.g)<.115f&&Mathf.Abs(a.g-a.b)<.145f;
            Color color=a*.57f;
            if(iron){
                color=new Color(.49f,.59f,.61f)*l*(.80f+pit*.44f);
                float rust=Mathf.Clamp01((spots-.54f)*5+Mathf.Max(0,a.r-a.b)*4);
                color=Color.Lerp(color,new Color(.45f,.234f,.124f)*l,rust*.93f);
                if(spots<.27f)color+=new Color(.13f,.16f,.14f);
            }
            if(fabric)color=new Color(.13f,.34f,.39f)*l;
            if(face){
                color=a*new Color(.57f,.65f,.58f);
                if(a.r>a.g*1.9f)color=new Color(.021f,.046f,.044f);
                if(a.g>.5f && a.b>.38f && a.r<.37f){
                    eyes[i]=new Color(.015f,.85f,.55f);
                    color=new Color(.06f,.46f,.33f);
                }
            }
            // Chest UV island runs sideways. Split the old imperial crest down its centre.
            float X=(v-.36f)/.051f,Y=(u-.445f)/.101f;
            float ax=Mathf.Abs(X);
            float top=ax<.48f?1-ax*1.23f:.41f+(ax-.48f)*.8f;
            bool crown=(Y>.235f&&Y<top&&ax<.76f+Y*.35f)||(Y>.05f&&Y<.17f&&ax<.81f);
            if(crown&&Mathf.Abs(X-.09f*Mathf.Sin(10*Y))>.061f&&pit>.27f)
                color=Color.Lerp(color,new Color(.79f,.59f,.27f),Mathf.Clamp01(1.34f-spots*1.25f));
            pixels[i]=new Color(color.r,color.g,color.b,1);
            metal[i]=new Color(iron?.68f:.035f,0,0,iron?.3f+pit*.29f:fabric?.31f:.16f);
        }
        src.SetPixels32(pixels);glow.SetPixels32(eyes);mask.SetPixels32(metal);
        var mat=Mat(Unit+"Materials/EnduraLegionary.mat","Universal Render Pipeline/Lit");
        mat.SetTexture("_BaseMap",Save("SaltIron",src,false));
        mat.SetTexture("_EmissionMap",Save("Eyes",glow,true));
        mat.SetTexture("_MetallicGlossMap",Save("Weathering",mask,true));
        mat.SetTexture("_BumpMap",Asset<Texture2D>("Assets/skeleton/Textures/76_Skeleton_Normal.png"));
        mat.globalIlluminationFlags=MaterialGlobalIlluminationFlags.BakedEmission;
        mat.SetColor("_EmissionColor",new Color(1.3f,1.3f,1.3f,1));
        mat.SetFloat("_Cull",0);
        mat.SetFloat("_Smoothness",.9f);
        foreach(string keyword in new[]{"_NORMALMAP","_METALLICSPECGLOSSMAP","_EMISSION"})mat.EnableKeyword(keyword);
        EditorUtility.SetDirty(mat);
        return mat;
    }
    public static void Install(){
        var scene=EditorSceneManager.GetActiveScene();
        if(scene.name!="DrownedLegionary" || Application.isPlaying)throw new System.Exception("Preview only");
        var preview=GameObject.Find("Drowned Legionary").GetComponent<LegionaryPreview>();
        var skin=preview.GetComponent<SkinnedMeshRenderer>();
        var ac=(AnimatorController)preview.actor.runtimeAnimatorController;
        if(!ac.layers[0].stateMachine.states.Any(s=>s.state.name=="Critical"))
            ac.AddMotion(Asset<AnimationClip>(Dir+"Shared/Animations/WeaponShieldRig/Critical.anim"));
        var fx=preview.GetComponent<CombatPreviewFX>();
        if(!fx)fx=preview.gameObject.AddComponent<CombatPreviewFX>();
        preview.fx=fx;fx.view=Camera.main;
        fx.chest=skin.bones.First(b=>b.name=="C_Chest_Jnt");
        var anchor=skin.bones.First(b=>b.name=="R_Weapon_Jnt");
        fx.tip=anchor.Find("Trail Point");
        if(!fx.tip){fx.tip=new GameObject("Trail Point").transform;fx.tip.SetParent(anchor,false);}
        fx.tip.localPosition=new Vector3(.142f,.571f,0);
        var all=new Vector4(1,1,0,0);
        fx.flare=Effect("Flare","Flare",0,all);
        fx.streak=Effect("Impact","HitTrace",0,new Vector4(1,.24f,0,.745f));
        fx.ribbon=Effect("Sweep","WeaponTrail02",1,all);
        fx.chain=Effect("Binding","Chain",1,all);
        fx.frost=Effect("Ice","Sts_Freeze_CausticM",0,all);
        fx.broken=Effect("Fracture","Sts_BeneficialEffectsBlocked_DefPlus_Shield",0,new Vector4(.296f,.335f,.681f,.073f));
        skin.sharedMaterial=Weather();
        var cam=Camera.main;
        cam.transform.position=new Vector3(1.75f,1.56f,4.78f);
        cam.transform.LookAt(new Vector3(0,.82f,0));
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(scene);
        if(!EditorSceneManager.SaveScene(scene))throw new System.Exception("Save failed");
    }
}
