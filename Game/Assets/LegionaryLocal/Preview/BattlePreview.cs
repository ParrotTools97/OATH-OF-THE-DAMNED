using System.Collections;
using System.Linq;
using Oath.Combat;
using Oath.Data;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class BattlePreview : MonoBehaviour
{
    public BalanceSettings balance;
    public ChampionDefinition hero;
    public EnemyDefinition opponent;
    public Animator knight, legionary;
    public CombatPreviewFX allyFX, enemyFX;
    public Camera view;
    public int seed=181;
    public bool Waiting {get;private set;}
    public bool Finished {get;private set;}
    public Battle Duel {get;private set;}
    public string Phase {get;private set;}
    public int Impacts {get;private set;}
    public double HeroHP {get;private set;}
    public double EnemyHP {get;private set;}
    public string Result {get;private set;}
    public int Choice {get;private set;}=-1;
    public SkillDefinition[] Skills {get;private set;}
    Fighter player,enemy;
    Vector3 home,far;
    Quaternion facing;
    Material iron;
    string message="",floating="",left="",right="",healing="";
    Vector3 hit;
    float hitTime=-10;
    int round;
    IlMecMotion motion;
    void Start()
    {
        home=knight.transform.position;
        far=legionary.transform.position;
        facing=knight.transform.rotation;
        motion=knight.gameObject.AddComponent<IlMecMotion>();
        iron=legionary.GetComponent<SkinnedMeshRenderer>().material;
        iron.EnableKeyword("_EMISSION");
        Skills=new[]{hero.Basic,hero.Active1,hero.Active2};
        StartCoroutine(Fight());
    }
    void OnDestroy(){if(iron)Destroy(iron);}
    public bool Choose(int index)
    {
        if(!Waiting || index<0 || index>=Skills.Length || !player.Ready(Skills[index]))return false;
        Choice=index;
        Waiting=false;
        return true;
    }
    public void Replay()
    {
        if(Finished)StartCoroutine(Fight());
    }
    void Update()
    {
        var kb=Keyboard.current;
        if(kb==null)return;
        if(kb.rKey.wasPressedThisFrame)Replay();
        else if(kb.digit1Key.wasPressedThisFrame||kb.spaceKey.wasPressedThisFrame)Choose(0);
        else if(kb.digit2Key.wasPressedThisFrame)Choose(1);
        else if(kb.digit3Key.wasPressedThisFrame)Choose(2);
    }
    static string Effects(Fighter f)=>string.Join("   ",f.Effects.Active.Select(e=>
        e.Definition.DisplayName.Replace("Increase Defense","DEF ↑").Replace("Decrease Accuracy","ACC ↓")
        .Replace("Decrease Attack","ATK ↓")+" ("+e.TurnsLeft+")"));
    void Sync()
    {
        HeroHP=player.HP;EnemyHP=enemy.HP;
        left=Effects(player);right=Effects(enemy);
    }
    IEnumerator Fight()
    {
        Finished=Waiting=false;
        motion.ResetPose();
        Impacts=0;Choice=-1;hitTime=-10;
        knight.transform.SetPositionAndRotation(home,facing);
        legionary.transform.position=far;
        knight.Play("Base Layer.IlMecGuard",0,0);
        legionary.Play("Base Layer.Idle",0,0);
        enemyFX.Begin("Idle");allyFX.Begin("Idle");
        Duel=new Battle(balance,seed+round++,new[]{hero},new ChampionDefinition[]{opponent});
        player=Duel.Fighters[0];enemy=Duel.Fighters[1];
        Sync();
        Phase="Endura";message="";Result="";
        yield return new WaitForSeconds(.65f);
        while(Duel.Outcome==BattleOutcome.InProgress)
        {
            var actor=Duel.NextActor();
            Sync();
            if(actor==null)break;
            bool mine=actor==player;
            int first=Duel.History.Count;
            Choice=-1;
            if(mine)
            {
                Phase="Your turn";Waiting=true;
                while(Waiting)yield return null;
                var skill=Skills[Choice];
                Duel.Use(skill,skill.Target==TargetRule.SingleEnemy?enemy:null);
            }
            else Duel.PlayEnemy();
            var events=Duel.History.Skip(first).ToArray();
            Phase=events.First(e=>e.Kind==BattleEventKind.SkillUsed).Detail;
            message=actor.Name;
            bool block=mine&&Choice==1;
            bool crit=events.Any(e=>e.Kind==BattleEventKind.DamageDealt&&e.Detail=="Critical");
            bool heavy=!mine&&(crit||Phase==opponent.Active1.DisplayName);
            var active=mine?knight:legionary;
            var passive=mine?legionary:knight;
            var fx=mine?allyFX:enemyFX;
            var from=mine?home:far;
            var to=mine?far:home;
            var direction=(to-from).normalized;
            var reached=block?from:to-direction*(mine?1.38f:1.55f);
            fx.Begin(block||crit||Choice==2?"Critical":"Attack");
            if(!block)
            {
                if(!mine)active.CrossFadeInFixedTime("Base Layer.Run",.06f);
                yield return Travel(active,from,reached,.34f);
                active.CrossFadeInFixedTime("Base Layer."+(mine?"OathboundStrike":heavy?"Critical":"Attack"),.07f,0,0);
            }
            float contact=block?.44f:mine?.70f:heavy?.987f:.347f;
            float duration=block?1.12f:mine?1.48f:heavy?2.75f:1.292f;
            if(mine)motion.Cast(Choice,contact);
            bool landed=false;
            bool dead=!(mine?enemy:player).Alive;
            if(!mine&&dead)duration=Mathf.Max(duration,contact+1.65f);
            float elapsed=0;
            while(elapsed<duration || !landed)
            {
                fx.Trail(!block && elapsed>contact-.14f && elapsed<contact+.19f);
                if(!landed && elapsed>=contact)
                {
                    landed=true;Impacts++;
                    Sync();
                    var damage=events.Where(e=>e.Kind==BattleEventKind.DamageDealt).Sum(e=>e.Amount);
                    var healed=events.Where(e=>e.Kind==BattleEventKind.Healed).Sum(e=>e.Amount);
                    var absorbed=events.Where(e=>e.Kind==BattleEventKind.Absorbed).Sum(e=>e.Amount);
                    floating=block?"GUARD":damage>0?(crit?"CRITICAL   ":"")+"−"+damage.ToString("0"):"";
                    if(absorbed>0)floating+=(damage>0?"   ":"")+"Blocked "+absorbed.ToString("0");
                    healing=healed>0?"+"+healed.ToString("0"):"";
                    message=string.Join("  •  ",events.Where(e=>e.Kind==BattleEventKind.EffectResolved).Select(e=>e.Detail));
                    hit=(block?home:to)+Vector3.up*1.25f;
                    hitTime=Time.time;fx.Burst(hit);
                    if(!mine)motion.React(dead,damage==0,heavy);
                    if(mine&&!block)passive.CrossFadeInFixedTime(dead?"Base Layer.Death":"Base Layer.Hit",.055f,0,0);
                }
                if(landed&&!block){
                    float t=elapsed-contact;
                    if(mine&&!dead&&t>.68f&&passive.GetCurrentAnimatorStateInfo(0).IsName("Base Layer.Hit")&&!passive.IsInTransition(0))
                        passive.CrossFadeInFixedTime("Base Layer.Idle",.09f);
                }
                yield return null;
                elapsed+=Time.deltaTime;
            }
            fx.Trail(false);
            passive.transform.position=to;
            if(!block)active.CrossFadeInFixedTime(mine?"Base Layer.IlMecGuard":"Base Layer.Idle",.12f);
            yield return Travel(active,reached,from,.34f);
            if(!dead&&mine&&!block)passive.CrossFadeInFixedTime("Base Layer.Idle",.1f);
            if(dead&&mine)yield return new WaitForSeconds(.62f);
        }
        Result=Duel.Outcome.ToString();Phase=Result;message="";Finished=true;
    }
    IEnumerator Travel(Animator unit,Vector3 start,Vector3 end,float seconds)
    {
        if(start==end)yield break;
        if(unit==knight)seconds=motion.Step(end-start);
        for(float t=0;t<seconds;t+=Time.deltaTime){
            unit.transform.position=Vector3.Lerp(start,end,Mathf.SmoothStep(0,1,t/seconds));
            yield return null;
        }
        unit.transform.position=end;
    }
    static readonly Color Ink=new(.018f,.043f,.078f,.94f), Gold=new(.95f,.78f,.45f);
    static void Fill(Rect area,Color color)
    {
        GUI.color=color;GUI.DrawTexture(area,Texture2D.whiteTexture);GUI.color=Color.white;
    }
    static void Label(Rect area,string value,int size,Color color,TextAnchor anchor=TextAnchor.MiddleCenter)
    {
        var style=new GUIStyle(GUI.skin.label){alignment=anchor,fontSize=size,fontStyle=FontStyle.Bold};
        style.normal.textColor=color;
        GUI.Label(area,value,style);
    }
    void Panel(float x,Fighter f,double hp,string effects,Color tint)
    {
        Fill(new Rect(x,18,318,72),Ink);
        Fill(new Rect(x,18,318,2),tint);
        Label(new Rect(x+12,22,294,32),f.Name,18,Color.white,TextAnchor.MiddleLeft);
        Label(new Rect(x+12,22,294,32),$"{hp:0} / {f.MaxHP:0}",14,Gold,TextAnchor.MiddleRight);
        Fill(new Rect(x+14,55,290,8),new Color(.14f,.17f,.21f));
        Fill(new Rect(x+14,55,290*(float)(hp/f.MaxHP),8),tint);
        Label(new Rect(x+4,65,310,24),effects,12,Color.white);
    }
    void OnGUI()
    {
        if(Duel==null)return;
        float scale=Mathf.Min(Screen.width/1100f,Screen.height/650f);
        float w=Screen.width/scale,h=Screen.height/scale;
        GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
        Panel(20,player,HeroHP,left,new Color(.28f,.71f,.97f));
        Panel(w-338,enemy,EnemyHP,right,new Color(.93f,.35f,.22f));
        Label(new Rect(w/2-180,15,360,22),"ENDURA     /     TURN  "+Duel.Turns,12,Gold);
        Label(new Rect(w/2-180,35,360,40),Phase,23,Color.white);
        Label(new Rect(w/2-200,75,400,30),message,13,Gold);
        float age=Time.time-hitTime;
        if(age<1.1f){
            var pt=view.WorldToScreenPoint(hit);
            var box=new Rect(pt.x/scale-200,Mathf.Max(102,h-pt.y/scale-94-age*45),400,46);
            Label(box,floating,25,Color.black);box.y-=2;Label(box,floating,25,Gold);
            if(healing.Length>0){
                var healBox=new Rect(20,93-age*12,318,38);
                Label(healBox,healing,21,new Color(.35f,1,.71f));
            }
        }
        for(int i=0;i<(Finished?1:3);i++){
            float x=w/2-111+(Finished?0:(i-1)*234);
            int cd=player.Cooldown(Skills[i]);
            bool enabled=Finished||Waiting&&player.Ready(Skills[i]);
            var r=new Rect(x,h-84,222,60);
            if(enabled&&GUI.Button(r,GUIContent.none,GUIStyle.none)){if(Finished)Replay();else Choose(i);}
            Fill(r,enabled&&r.Contains(Event.current.mousePosition)?new Color(.1f,.24f,.37f):Ink);
            Fill(new Rect(x,h-84,222,2),enabled?Gold:Color.gray);
            Label(new Rect(x,h-81,222,20),Finished?"R":cd>0?"COOLDOWN   "+cd:"A"+(i+1),12,Gold);
            Label(new Rect(x,h-63,222,32),Finished?"Replay":Skills[i].DisplayName,16,enabled?Color.white:Color.gray);
        }
        GUI.matrix=Matrix4x4.identity;
    }
}
