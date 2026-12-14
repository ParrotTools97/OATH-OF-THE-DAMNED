using System;
using System.Collections;
using Oath.Combat;
using Oath.Data;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Oath.Presentation
{
    // One isolated A1 exchange per trial. Never change the roster or the encounter assets.
    public sealed class StrikePreview : MonoBehaviour
    {
        public Animator knight;
        public Camera previewCamera;
        public BalanceSettings balance;
        public ChampionDefinition hero;
        public EnemyDefinition opponent;
        public Transform target;
        public Light flash;
        public int firstSeed = 181;
        public bool Busy { get; private set; }
        public int Completed { get; private set; }
        public double LastDamage { get; private set; }

        const float Contact = .70f;
        const float ClipLength = 1.48f;
        Vector3 portrait, rest;
        Quaternion orientation;
        Button action;
        Text label, status, health, number;
        RectTransform hud;
        int trial;

        void Start()
        {
            portrait = previewCamera.transform.position;
            orientation = previewCamera.transform.rotation;
            rest = target.position;
            BuildHud();
            ResetView();
        }

        void Update()
        {
            if (Keyboard.current?.spaceKey.wasPressedThisFrame == true) Strike();
        }

        public void Strike()
        {
            if (!Busy && action != null) StartCoroutine(Exchange());
        }

        IEnumerator Exchange()
        {
            Busy = true;
            action.interactable = false;
            LastDamage = 0;
            try
            {
                var battle = new Battle(balance, firstSeed + trial++, new[] {hero}, new ChampionDefinition[] {opponent});
                var defender = battle.Fighters[0];
                var enemy = battle.Fighters[1];
                previewCamera.transform.position = new Vector3(1.63f, 1.93f, -3.48f);
                previewCamera.transform.LookAt(new Vector3(0, 1.02f, .52f));
                target.gameObject.SetActive(true);
                label.text = "TRAINING   /   " + trial.ToString("00");
                ShowHP(defender, enemy);
                var actor = battle.NextActor();
                if (actor == enemy)
                {
                    battle.Use(opponent.Basic, defender);
                    status.text = opponent.Basic.DisplayName + "   /   −" + (defender.MaxHP - defender.HP).ToString("0") + " HP";
                    ShowHP(defender, enemy);
                    yield return new WaitForSeconds(.85f);
                    actor = battle.NextActor();
                }
                if (actor != defender) throw new InvalidOperationException("Preview requires a living Il-Mec ready for A1.");
                int start = battle.History.Count;
                battle.Use(hero.Basic, enemy);
                string effect = "";
                for (int i = start; i < battle.History.Count; i++)
                {
                    var e = battle.History[i];
                    if (e.Team != enemy.Team) continue;
                    if (e.Kind == BattleEventKind.DamageDealt) LastDamage += e.Amount;
                    if (e.Kind == BattleEventKind.EffectResolved) effect = e.Detail;
                }
                status.text = hero.Basic.DisplayName;
                knight.CrossFadeInFixedTime("Base Layer.OathboundStrike", .10f, 0, 0);
                // Follow playback rather than wall time, even at low frame rates.
                yield return null;
                float timeout = Time.time + 4;
                while (Time.time < timeout)
                {
                    var state = knight.GetCurrentAnimatorStateInfo(0);
                    if (state.IsName("Base Layer.OathboundStrike") && state.normalizedTime * ClipLength >= Contact) break;
                    yield return null;
                }
                if (Time.time >= timeout) throw new InvalidOperationException("Strike did not reach contact.");
                ShowHP(defender, enemy);
                status.text = effect;
                number.text = "−" + LastDamage.ToString("0");
                float hitTime = Time.time;
                while (Time.time - hitTime < 1f)
                {
                    float t = Time.time - hitTime;
                    flash.intensity = 5 * Mathf.Exp(-14 * t);
                    target.position = rest + Vector3.forward * (.18f * Mathf.Sin(Mathf.PI * Mathf.Min(1, t * 2.5f)));
                    Vector3 pixel = previewCamera.WorldToScreenPoint(target.position + Vector3.up * (.27f + t * .45f));
                    RectTransformUtility.ScreenPointToLocalPointInRectangle(hud, pixel, null, out var point);
                    number.rectTransform.anchoredPosition = point;
                    number.color = new Color(1,.83f,.44f,Mathf.Clamp01(3 - 3*t));
                    yield return null;
                }
                knight.CrossFadeInFixedTime("Base Layer.IlMecGuard", .14f, 0, 0);
                yield return new WaitForSeconds(.8f);
                Completed++;
            }
            finally { ResetView(); }
        }

        void ShowHP(Fighter player, Fighter foe)
        {
            health.text = $"{player.Name}   {player.HP:0} / {player.MaxHP:0}      •      {foe.Name}   {foe.HP:0} / {foe.MaxHP:0}";
        }

        void ResetView()
        {
            target.position = rest;
            flash.intensity = 0;
            target.gameObject.SetActive(false);
            previewCamera.transform.SetPositionAndRotation(portrait, orientation);
            number.text = "";
            label.text = "A1    OATHBOUND STRIKE     [ SPACE ]";
            if (Completed == 0) status.text = "IL-MEC    /    DEFENDER OF ENDURA";
            else status.text = $"Trial {Completed}    •    {LastDamage:0} damage    •    {status.text}";
            action.interactable = true;
            Busy = false;
        }

        void BuildHud()
        {
            if (!EventSystem.current)
                new GameObject("Preview input", typeof(EventSystem), typeof(InputSystemUIInputModule));
            var canvas = new GameObject("Strike HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            hud = (RectTransform)canvas.transform;
            var scale = canvas.GetComponent<CanvasScaler>();
            scale.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scale.referenceResolution = new Vector2(1280,720);
            scale.matchWidthOrHeight = .65f;
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Text Line(string id, Transform parent, float anchor, float y, float width, int size)
            {
                var text = new GameObject(id, typeof(Text)).GetComponent<Text>();
                var rect = text.rectTransform;
                rect.SetParent(parent,false);
                rect.anchorMin = rect.anchorMax = new Vector2(.5f,anchor);
                rect.sizeDelta = new Vector2(width,46);
                rect.anchoredPosition = new Vector2(0,y);
                text.font = font;
                text.fontSize = size;
                text.alignment = TextAnchor.MiddleCenter;
                text.raycastTarget = false;
                text.gameObject.AddComponent<Shadow>();
                return text;
            }
            status = Line("Result",hud,1,-23,760,19);
            health = Line("HP",hud,1,-49,760,16);
            number = Line("Damage",hud,.5f,0,240,38);
            var plate = new GameObject("A1",typeof(Image),typeof(Button)).GetComponent<Image>();
            plate.rectTransform.SetParent(hud,false);
            plate.rectTransform.anchorMin = plate.rectTransform.anchorMax = new Vector2(.5f,0);
            plate.rectTransform.anchoredPosition = new Vector2(0,39);
            plate.rectTransform.sizeDelta = new Vector2(340,48);
            plate.color = new Color(.035f,.09f,.18f,.98f);
            action = plate.GetComponent<Button>();
            action.targetGraphic = plate;
            action.onClick.AddListener(Strike);
            label = Line("Action",plate.transform,.5f,0,340,17);
            label.color = new Color(1,.83f,.47f);
        }
    }
}
