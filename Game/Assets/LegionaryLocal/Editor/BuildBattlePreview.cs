using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using Oath.Presentation;
public static class BuildBattlePreview
{
    const string Root="Assets/LegionaryLocal/";
    const string Path=Root+"BattlePreview.unity";
    static void Remove(GameObject obj){if(obj)Object.DestroyImmediate(obj);}
    public static void Build()
    {
        if(Application.isPlaying||SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty||System.IO.File.Exists(Path))
            throw new System.InvalidOperationException("Needs a clean single scene and unused preview path.");
        if(!AssetDatabase.CopyAsset("Assets/Scenes/characterPreview.unity",Path))throw new System.Exception("Copy failed");
        var scene=EditorSceneManager.OpenScene(Path);
        var trial=Object.FindFirstObjectByType<StrikePreview>();
        var duel=new GameObject("Battle Preview").AddComponent<BattlePreview>();
        duel.knight=trial.knight;duel.view=trial.previewCamera;
        duel.balance=trial.balance;duel.hero=trial.hero;duel.opponent=trial.opponent;
        Remove(trial.gameObject);
        var other=EditorSceneManager.OpenScene(Root+"DrownedLegionary.unity",OpenSceneMode.Additive);
        try{
            var source=other.GetRootGameObjects().Single(o=>o.GetComponent<LegionaryPreview>());
            var foe=Object.Instantiate(source);
            SceneManager.MoveGameObjectToScene(foe,scene);
            foe.name="Drowned Legionary";
            Object.DestroyImmediate(foe.GetComponent<LegionaryPreview>());
            duel.legionary=foe.GetComponent<Animator>();
            duel.enemyFX=foe.GetComponent<CombatPreviewFX>();
            duel.enemyFX.view=duel.view;
        }finally{EditorSceneManager.CloseScene(other,true);}
        var hero=duel.knight.transform;
        PrefabUtility.UnpackPrefabInstance(hero.gameObject,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);
        hero.SetPositionAndRotation(new Vector3(0,0,-1.34f),Quaternion.identity);
        duel.legionary.transform.SetPositionAndRotation(new Vector3(0,0,1.34f),Quaternion.Euler(0,180,0));
        var mace=hero.GetComponentsInChildren<Transform>().First(o=>o.name=="Il-Mec Mace");
        var tip=new GameObject("Trail Point").transform;
        tip.SetParent(mace,false);tip.localPosition=Vector3.up*.757f;
        var fx=hero.gameObject.AddComponent<CombatPreviewFX>();
        duel.allyFX=fx;
        EditorUtility.CopySerialized(duel.enemyFX,fx);
        fx.chest=hero.GetComponentsInChildren<Transform>().First(o=>o.name=="spine_03");
        fx.tip=tip;fx.view=duel.view;
        foreach(var name in new[]{"Dais","Gilt Inlay","Footing"}){
            var floor=GameObject.Find(name).transform;
            floor.localRotation=Quaternion.identity;floor.localPosition=Vector3.zero;
            floor.localScale=new Vector3(2.62f,1,2.62f);
        }
        duel.view.transform.position=new Vector3(2.25f,2.12f,-4.32f);
        duel.view.transform.LookAt(new Vector3(0,.84f,-.21f));
        duel.view.fieldOfView=43;
        var rim=GameObject.Find("Azure Rim").GetComponent<Light>();
        rim.transform.position=new Vector3(-1.6f,2,-2.5f);rim.intensity=8;
        var fill=GameObject.Find("Cool Fill").GetComponent<Light>();
        fill.transform.position=new Vector3(-1.9f,2.32f,-.65f);fill.intensity=10;
        var key=GameObject.Find("Warm Key").GetComponent<Light>();
        key.transform.position=new Vector3(1.7f,2.85f,.12f);key.intensity=11;
        if(!EditorSceneManager.SaveScene(scene))throw new System.Exception("Battle preview save failed.");
    }
}
