using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Import only static scenery. No cameras, behaviours or gameplay from the source scene.
public static class HydraLayout
{
    const string Source = "Assets/External/Hydra/Hydra.unity";
    const string Destination = "Assets/_Game/Scenes/HydraBattlePreview.unity";
    const string Folder = "Assets/_Game/Environments/Hydra";

    [MenuItem("Oath/Environment/Create Hydra layout")]
    public static void Build()
    {
        if (Application.isPlaying || EditorSceneManager.sceneCount != 1 || SceneManager.GetActiveScene().isDirty)
            throw new InvalidOperationException("Save your scene and leave Play mode first.");
        if (!System.IO.File.Exists(Source) || System.IO.File.Exists(Destination))
            throw new InvalidOperationException("Needs local Hydra source and an unused preview destination.");
        if (!AssetDatabase.IsValidFolder(Folder + "/Materials"))
            AssetDatabase.CreateFolder(Folder, "Materials");

        var source = EditorSceneManager.OpenPreviewScene(Source);
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        try
        {
            SceneManager.SetActiveScene(scene);
            var group = new GameObject("Flooded ruins").transform;
            var renderers = source.GetRootGameObjects().SelectMany(o => o.GetComponentsInChildren<MeshRenderer>(true))
                .Where(r => r.enabled && r.sharedMaterial && r.sharedMaterial.name.StartsWith("Dungeon_01_Hydra_")).ToArray();
            var floor = renderers.Single(r => r.name.EndsWith("_floor"));
            var rock = renderers.First(r => r.name.EndsWith("_props_1"));
            var stone = Surface(floor.sharedMaterial, "Floor", 2.5f);
            var ruins = Surface(rock.sharedMaterial, "Ruins", 2.6f);
            var floorMesh = floor.GetComponent<MeshFilter>().sharedMesh;
            // Static batching stores positions in world space. Bind each submesh exactly once.
            int floorIndex = new SerializedObject(floor).FindProperty("m_StaticBatchInfo.firstSubMesh").intValue;
            var surfaces = Enumerable.Repeat(ruins, floorMesh.subMeshCount).ToArray();
            surfaces[floorIndex] = stone;
            Place(group, "Platforms and ruins", floorMesh, surfaces);
            foreach (var r in renderers)
            {
                var mesh = r.GetComponent<MeshFilter>().sharedMesh;
                if (mesh == floorMesh) continue;
                if (r.name.EndsWith("_back"))
                {
                    Place(group, "Cavern", mesh, new[] {
                        Surface(r.sharedMaterials[0], "Cavern", .6f),
                        Surface(r.sharedMaterials[1], "Silhouette", .6f) });
                    continue;
                }
                var water = r.name.EndsWith("_water");
                var obj = Place(group, water ? "Tidal water" : "Stone relief", mesh,
                    new[] { water ? Surface(r.sharedMaterial, "Water", 1) : ruins });
                obj.SetPositionAndRotation(r.transform.position, r.transform.rotation);
                obj.localScale = r.transform.lossyScale;
            }

            var formations = new GameObject("Round 0 - formation guides").transform;
            var vertices = floorMesh.vertices;
            var triangles = floorMesh.GetTriangles(floorIndex);
            for (int side = 0; side < 2; side++)
            {
                var parent = new GameObject(side == 0 ? "Champions" : "Legionaries").transform;
                parent.SetParent(formations);
                for (int i = 0; i < 4; i++)
                {
                    float x = side == 0 ? 1.55f + (i%2)*1.1f : -2.85f + (i%2)*1.15f;
                    float z = side == 0 ? -2.12f + i*1.78f : -3.35f + i*1.69f;
                    if (side == 0 && i == 2) z -= .25f; // Keep the far-right enemy visible.
                    float y = Height(vertices, triangles, x, z);
                    var slot = new GameObject("Slot " + (i+1)).transform;
                    slot.SetParent(parent);
                    slot.position = new Vector3(x,y,z);
                    slot.forward = side == 0 ? Vector3.left : Vector3.right;
                }
            }

            var camera = new GameObject("Round 0 - framing", typeof(Camera)).GetComponent<Camera>();
            camera.tag = "MainCamera";
            camera.transform.position = new Vector3(12.6f,8.65f,3.46f);
            camera.transform.LookAt(new Vector3(0,.60f,.08f));
            camera.fieldOfView = 31;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.035f,.09f,.105f);
            var key = new GameObject("Cavern skylight").AddComponent<Light>();
            key.type = LightType.Directional;
            key.transform.rotation = Quaternion.Euler(51, -125, 0);
            key.color = new Color(.78f,.94f,1);
            key.intensity = 1.4f;
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.32f,.42f,.47f);
            AddDrift();
            AddAtmosphere();
            ConfigureLighting();
            if (!EditorSceneManager.SaveScene(scene, Destination)) throw new Exception("Preview save failed.");
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(source);
            EditorSceneManager.CloseScene(scene, true);
        }
        EditorSceneManager.OpenScene(Destination);
    }

    public static void AddAtmosphere()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.path != Destination && scene.path != "")
            throw new InvalidOperationException("Open the Hydra environment first.");
        if (GameObject.Find("Waterline atmosphere")) return;
        var shader = Shader.Find("Oath/Environment/Marsh Fire");
        if (!shader || ShaderUtil.ShaderHasError(shader)) throw new InvalidOperationException("Check Marsh Fire shader.");
        var quad = Resources.GetBuiltinResource<Mesh>("Quad.fbx");
        if (!quad) throw new InvalidOperationException("Missing Unity quad.");
        Material SurfaceFX(string name, bool veil)
        {
            string path = Folder+"/Materials/"+name+".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material) return material;
            material = new Material(shader);
            material.SetFloat("_Mist",veil ? 1 : 0);
            material.SetFloat("_Intensity",veil ? .65f : 1.15f);
            AssetDatabase.CreateAsset(material,path);
            return material;
        }
        var flame = SurfaceFX("MarshFire",false);
        var mist = SurfaceFX("LowMist",true);
        var root = new GameObject("Waterline atmosphere").transform;
        void Sheet(Material mat, float x, float z, float width, float height)
        {
            var obj = Place(root,mat.name,quad,new[] { mat });
            obj.position = new Vector3(x,height*.5f+.026f,z);
            obj.localScale = new Vector3(width,height,1);
            var renderer = obj.GetComponent<MeshRenderer>();
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.localBounds = new Bounds(Vector3.zero,new Vector3(1,1,width));
        }
        Sheet(flame,-1.5f,-6.6f,1.1f,1.45f);
        Sheet(flame,-2.72f,5.9f,.96f,1.12f);
        Sheet(flame,-7.3f,1.4f,1.24f,1.56f);
        Sheet(mist,-3,-6,6,.83f);
        Sheet(mist,-4,5.8f,5,.95f);
        Sheet(mist,-8,.6f,9,1.34f);
        Sheet(mist,-11,-4,11,1.8f);
    }

    public static void ConfigureLighting()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.path != Destination && scene.path != "")
            throw new InvalidOperationException("Open the Hydra environment first.");
        var roots = scene.GetRootGameObjects();
        var camera = roots.Single(o => o.name == "Round 0 - framing").GetComponent<Camera>();
        var key = roots.Single(o => o.name == "Cavern skylight").GetComponent<Light>();
        // The distant shell must not block the entire arena.
        roots.Single(o => o.name == "Flooded ruins").transform.Find("Cavern")
            .GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
        key.transform.rotation = Quaternion.Euler(32, 63, 0);
        key.color = new Color(.86f, .94f, 1);
        key.intensity = 1.58f;
        key.shadows = LightShadows.Soft;
        key.shadowStrength = .83f;
        key.shadowBias = .045f;
        key.shadowNormalBias = .24f;
        RenderSettings.sun = key;
        RenderSettings.ambientLight = new Color(.23f,.32f,.39f);
        var data = camera.GetUniversalAdditionalCameraData();
        data.renderPostProcessing = true;
        data.requiresDepthTexture = true;
        data.requiresColorTexture = true;
        data.renderShadows = true;
        data.volumeLayerMask = 1;
        camera.allowHDR = true;
        var path = Folder + "/HydraGrade.asset";
        var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
        if (!profile)
        {
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile,path);
            var bloom = profile.Add<Bloom>();
            bloom.threshold.Override(.68f);
            bloom.intensity.Override(.52f);
            bloom.scatter.Override(.72f);
            var grade = profile.Add<ColorAdjustments>();
            grade.postExposure.Override(.25f);
            grade.contrast.Override(13);
            grade.saturation.Override(-7);
            var tone = profile.Add<Tonemapping>();
            tone.mode.Override(TonemappingMode.Neutral);
            var vignette = profile.Add<Vignette>();
            vignette.intensity.Override(.22f);
            vignette.smoothness.Override(.55f);
            foreach (var component in profile.components)
            {
                component.name = component.GetType().Name;
                AssetDatabase.AddObjectToAsset(component,profile);
            }
            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssetIfDirty(profile);
        }
        var obj = roots.SingleOrDefault(o => o.name == "Hydra grade") ?? new GameObject("Hydra grade");
        if (!obj.TryGetComponent<Volume>(out var volume)) volume = obj.AddComponent<Volume>();
        volume.isGlobal = true;
        volume.priority = 10;
        volume.sharedProfile = profile;
    }

    public static void AddDrift()
    {
        if (GameObject.Find("Water wisps")) return;
        var path = Folder + "/Materials/Drift.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!material)
        {
            material = new Material(Shader.Find("Oath/Environment/Drift"));
            AssetDatabase.CreateAsset(material,path);
        }
        var parent = new GameObject("Water wisps").transform;
        foreach (var center in new[] {new Vector3(-1.5f,.14f,-6.6f),new Vector3(-2.72f,.14f,5.9f),new Vector3(-7.3f,.14f,1.4f)})
        {
            var bank = new GameObject("Drift");
            bank.transform.SetParent(parent);
            bank.transform.position = center;
            var ps = bank.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.startSize = new ParticleSystem.MinMaxCurve(.13f,.39f);
            main.startLifetime = new ParticleSystem.MinMaxCurve(3,6);
            main.startSpeed = 0;
            main.startColor = new Color(.28f,1,.76f,.86f);
            main.maxParticles = 24;
            main.prewarm = true;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(3,.2f,2);
            var velocity = ps.velocityOverLifetime;
            velocity.enabled = true;
            velocity.x = .085f;
            velocity.y = .28f;
            velocity.z = -.035f;
            var emission = ps.emission;
            emission.rateOverTime = 3;
            var fade = ps.colorOverLifetime;
            fade.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(new[] {new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},
                new[] {new GradientAlphaKey(0,0),new GradientAlphaKey(1,.28f),new GradientAlphaKey(0,1)});
            fade.color = gradient;
            bank.GetComponent<ParticleSystemRenderer>().sharedMaterial = material;
        }
    }

    static Transform Place(Transform parent, string label, Mesh mesh, Material[] surfaces)
    {
        var obj = new GameObject(label, typeof(MeshFilter), typeof(MeshRenderer));
        obj.transform.SetParent(parent);
        obj.GetComponent<MeshFilter>().sharedMesh = mesh;
        obj.GetComponent<MeshRenderer>().sharedMaterials = surfaces;
        return obj.transform;
    }

    static Material Surface(Material source, string label, float exposure)
    {
        var path = Folder + "/Materials/" + label + ".mat";
        var saved = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (saved) return saved;
        var shader = Shader.Find("Oath/Environment/" + (label == "Water" ? "Tidal Water" : "Drowned Stone"));
        if (!shader || ShaderUtil.ShaderHasError(shader)) throw new Exception("Check environment shader compilation.");
        var mat = new Material(shader);
        foreach (var key in new[] {"_MainTex","_SecondTex","_Bump","_LightMap"})
            if (source.HasProperty(key) && mat.HasProperty(key)) mat.SetTexture(key,source.GetTexture(key));
        if (label == "Water")
        {
            foreach (var key in new[] {"_PanUV01_UV02","_scaleUV01_UV02","_waterColorIn","_waterColorOut"})
                mat.SetVector(key,source.GetVector(key));
            foreach (var key in new[] {"_SpeedScale","_FresnelPower","_reflectionStrength"})
                mat.SetFloat(key,source.GetFloat(key));
        }
        else
        {
            mat.SetFloat("_Exposure",exposure);
            mat.SetFloat("_Floor",label == "Floor" ? 1 : 0);
            mat.SetFloat("_Backdrop",label == "Cavern" || label == "Silhouette" ? 1 : 0);
            mat.SetFloat("_Cutoff",label == "Silhouette" ? .48f : 0);
        }
        AssetDatabase.CreateAsset(mat,path);
        return mat;
    }

    // Sample the floor triangle below each slot without requiring gameplay colliders.
    static float Height(Vector3[] vertices, int[] triangles, float x, float z)
    {
        for (int i = 0; i < triangles.Length; i += 3)
        {
            var a = vertices[triangles[i]];
            var b = vertices[triangles[i+1]] - a;
            var c = vertices[triangles[i+2]] - a;
            float determinant = b.x*c.z - b.z*c.x;
            if (Mathf.Abs(determinant) < .00001f) continue;
            float u = ((x-a.x)*c.z - (z-a.z)*c.x)/determinant;
            float v = ((z-a.z)*b.x - (x-a.x)*b.z)/determinant;
            if (u >= 0 && v >= 0 && u+v <= 1) return a.y + u*b.y + v*c.y;
        }
        throw new Exception("Formation outside the floor mesh.");
    }
}
