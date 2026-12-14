using UnityEngine;
using UnityEngine.InputSystem;

public sealed class LegionaryPreview : MonoBehaviour
{
    public Animator actor;
    public static readonly string[] Actions = {"Idle","Run","Attack","Hit","Death","Critical"};
    static readonly string[] Effects = {"Ice","Defense","Freeze","Slow"};
    public CombatPreviewFX fx;
    bool struck;
    float thaw;
    Material wornIron;
    void Awake()
    {
        wornIron=actor.GetComponent<SkinnedMeshRenderer>().material;
        wornIron.EnableKeyword("_EMISSION");
    }
    void OnDestroy(){if(wornIron)Destroy(wornIron);}
    int current;
    public void Show(int index)
    {
        if(index<0 || index>=10)return;
        actor.speed=1;
        thaw=0;
        struck=false;
        current = index;
        if(fx)fx.Begin(index<6?Actions[index]:Effects[index-6]);
        if(index>=6){
            actor.Play("Base Layer.Idle",0,.25f);
            if(index==8){actor.speed=0;thaw=Time.time+2.4f;}
            else if(index==9){actor.speed=.45f;thaw=Time.time+2.4f;}
            return;
        }
        actor.CrossFadeInFixedTime("Base Layer." + Actions[index], .09f, 0, 0);
    }
    void Update()
    {
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.digit1Key.wasPressedThisFrame) Show(0);
            if (kb.digit2Key.wasPressedThisFrame) Show(1);
            if (kb.spaceKey.wasPressedThisFrame || kb.digit3Key.wasPressedThisFrame) Show(2);
            if (kb.digit4Key.wasPressedThisFrame) Show(3);
            if (kb.digit5Key.wasPressedThisFrame) Show(4);
            if (kb.digit6Key.wasPressedThisFrame) Show(5);
            if (kb.digit7Key.wasPressedThisFrame) Show(6);
            if (kb.digit8Key.wasPressedThisFrame) Show(7);
            if (kb.digit9Key.wasPressedThisFrame) Show(8);
            if (kb.digit0Key.wasPressedThisFrame) Show(9);
        }
        if(thaw>0 && Time.time>=thaw){actor.speed=1;thaw=0;}
        if ((current==2 || current==3 || current==5) && !actor.IsInTransition(0))
        {
            var state=actor.GetCurrentAnimatorStateInfo(0);
            if (state.IsName("Base Layer."+Actions[current]) && state.normalizedTime>=.97f) Show(0);
        }
    }
    // Read the animated transform after the Animator has evaluated the pose.
    void LateUpdate()
    {
        if(!fx || (current!=2 && current!=5))return;
        var state=actor.GetCurrentAnimatorStateInfo(0);
        if(!state.IsName("Base Layer."+Actions[current]))return;
        float time=state.normalizedTime*state.length;
        bool crit=current==5;
        fx.Trail(time>=(crit?.8643f:.2835f) && time<(crit?1.1589f:.6286f));
        if(!struck && time>=(crit?.987f:.34654f)){
            struck=true;
            fx.Burst(fx.tip.position);
        }
    }
    void OnGUI()
    {
        float width = Mathf.Min(128,Screen.width/5f);
        for(int i=0;i<10;i++)
        {
            GUI.backgroundColor = current == i ? new Color(.32f,.92f,.86f) : Color.white;
            if(GUI.Button(new Rect(Screen.width*.5f+(i%5-2.5f)*width,Screen.height-86+i/5*39,width-3,36),
                (i==2?"Space":((i+1)%10).ToString())+"   "+(i<6?Actions[i]:Effects[i-6]))) Show(i);
        }
        GUI.backgroundColor=Color.white;
    }
}
