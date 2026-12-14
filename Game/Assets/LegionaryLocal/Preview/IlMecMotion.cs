using UnityEngine;
using B = UnityEngine.HumanBodyBones;

// BattlePreview only. Layer weight shifts over the Humanoid controller after animation sampling.
public sealed class IlMecMotion : MonoBehaviour
{
    enum Pose { Guard, Travel, Strike, Ward, Judgement, Block, Hit, Heavy, Fall }
    Pose pose;
    float start, duration, contact, distance;
    int steps;
    Transform hips, chest, head, shield, sword;
    Leg left, right;

    void Awake()
    {
        var rig = GetComponent<Animator>();
        hips = rig.GetBoneTransform(B.Hips);
        chest = rig.GetBoneTransform(B.Chest);
        head = rig.GetBoneTransform(B.Head);
        shield = rig.GetBoneTransform(B.LeftUpperArm);
        sword = rig.GetBoneTransform(B.RightUpperArm);
        left = new Leg(rig, true);
        right = new Leg(rig, false);
    }

    void Begin(Pose next)
    {
        pose = next;
        start = Time.time;
    }

    public void ResetPose() => Begin(Pose.Guard);

    public float Step(Vector3 delta)
    {
        distance = Vector3.Dot(delta, transform.forward);
        steps = Mathf.Max(2, Mathf.RoundToInt(Mathf.Abs(distance) / .62f));
        duration = steps * .17f;
        Begin(Pose.Travel);
        return duration;
    }

    public void Cast(int skill, float impact)
    {
        contact = impact;
        Begin(skill == 1 ? Pose.Ward : skill == 2 ? Pose.Judgement : Pose.Strike);
    }

    public void React(bool killed, bool blocked, bool heavy) =>
        Begin(killed ? Pose.Fall : blocked ? Pose.Block : heavy ? Pose.Heavy : Pose.Hit);

    static float Ease(float t, float a, float b) =>
        Mathf.SmoothStep(0, 1, Mathf.InverseLerp(a, b, t));

    void Tilt(Transform bone, float pitch, float yaw = 0, float roll = 0)
    {
        var basis = transform.rotation;
        bone.rotation = basis * Quaternion.Euler(pitch, yaw, roll) * Quaternion.Inverse(basis) * bone.rotation;
    }

    void LateUpdate()
    {
        if (pose == Pose.Guard) return;
        float t = Time.time - start;
        var forward = transform.forward;
        var l = left.Foot.position;
        var r = right.Foot.position;
        if (pose == Pose.Travel)
        {
            float u = Mathf.Clamp01(t / duration);
            float phase = Mathf.SmoothStep(0,1,u) * steps * Mathf.PI;
            float weight = Mathf.Sin(phase);
            float lift = weight * weight;
            hips.position -= Vector3.up * (.065f * Mathf.Sin(Mathf.PI*u) + .035f * lift);
            Tilt(chest, 12 * Mathf.Sign(distance) * Mathf.Sin(Mathf.PI*u), 9 * weight);
            Tilt(sword, 15 * weight);
            float stride = -Mathf.Cos(phase) * distance / steps * .46f *
                Mathf.Min(1, phase, steps*Mathf.PI-phase);
            l += forward * stride + Vector3.up * (weight > 0 ? .145f * lift : 0);
            r -= forward * stride - Vector3.up * (weight < 0 ? .145f * lift : 0);
        }
        else if (pose == Pose.Fall)
        {
            // Knees buckle first. Roll the torso forward, then settle on the armour.
            float knees = Ease(t,.12f,.72f);
            float fall = Ease(t,.58f,1.22f);
            float settle = Ease(t,1.22f,1.35f) - Ease(t,1.35f,1.55f);
            hips.position += forward * (.34f*knees + .36f*fall) - Vector3.up * (.39f*knees + .34f*fall - .035f*settle);
            Tilt(hips, 87*fall);
            Tilt(chest, 26*(knees-fall) - 13*(Ease(t,0,.1f)-Ease(t,.1f,.32f)), 0, 7*knees);
            Tilt(head, 19*(knees-fall));
            Tilt(shield, 38*knees, 0, -21*knees);
            Tilt(sword, 42*knees, 0, 26*knees);
            l -= forward * (.18f*knees);
            r -= forward * (.13f*knees);
        }
        else if (pose == Pose.Block || pose == Pose.Hit || pose == Pose.Heavy)
        {
            bool block = pose == Pose.Block;
            float force = pose == Pose.Heavy ? 1.4f : block ? .48f : 1;
            float snap = (Ease(t,0,.085f) - Ease(t,.085f,.39f)) * force;
            float brace = (Ease(t,.05f,.2f) - Ease(t,.2f,.56f)) * force;
            hips.position -= forward * (.085f*snap) + Vector3.up * (.07f*brace);
            Tilt(chest, -17*snap + 8*brace, -12*snap);
            Tilt(head, -10*snap + 5*brace);
            Tilt(shield, (block ? -48 : 12)*snap);
            Tilt(sword, 18*snap);
        }
        else
        {
            float wind = Ease(t,0,contact-.12f) - Ease(t,contact-.12f,contact+.04f);
            float drive = Ease(t,contact-.18f,contact) - Ease(t,contact+.09f,contact+.49f);
            if (pose == Pose.Ward)
            {
                float hold = Ease(t,0,contact) - Ease(t,.73f,1.09f);
                hips.position -= Vector3.up * (.12f*hold);
                Tilt(chest, 9*hold, 19*hold);
                Tilt(shield, -39*hold - 10*drive);
                Tilt(sword, 19*hold);
            }
            else
            {
                bool royal = pose == Pose.Judgement;
                hips.position += forward * ((royal ? .21f : .14f)*drive - .055f*wind)
                    - Vector3.up * (.055f*wind + .095f*drive);
                Tilt(chest, (royal ? -13 : -4)*wind + (royal ? 19 : 7)*drive, 8*wind-9*drive);
                if (royal)
                {
                    Tilt(sword, -34*wind + 12*drive);
                    Tilt(shield, 16*wind, 0, -26*drive);
                }
                // The authored attack already animates the legs.
                return;
            }
        }
        left.Place(l,forward);
        right.Place(r,forward);
    }

    // Solve the hip/knee triangle while keeping the animated ankle orientation.
    sealed class Leg
    {
        readonly Transform thigh, shin;
        public readonly Transform Foot;
        public Leg(Animator rig, bool left)
        {
            thigh = rig.GetBoneTransform(left ? B.LeftUpperLeg : B.RightUpperLeg);
            shin = rig.GetBoneTransform(left ? B.LeftLowerLeg : B.RightLowerLeg);
            Foot = rig.GetBoneTransform(left ? B.LeftFoot : B.RightFoot);
        }

        public void Place(Vector3 target, Vector3 forward)
        {
            var ankle = Foot.rotation;
            float a = Vector3.Distance(thigh.position,shin.position);
            float b = Vector3.Distance(shin.position,Foot.position);
            var delta = target - thigh.position;
            float d = Mathf.Clamp(delta.magnitude, Mathf.Abs(a-b)+.001f, a+b-.001f);
            float x = (a*a-b*b+d*d)/(2*d);
            var pole = Vector3.ProjectOnPlane(forward,delta).normalized;
            var knee = delta.normalized*x + pole*Mathf.Sqrt(Mathf.Max(0,a*a-x*x));
            thigh.rotation = Quaternion.FromToRotation(shin.position-thigh.position,knee)*thigh.rotation;
            shin.rotation = Quaternion.FromToRotation(Foot.position-shin.position,target-shin.position)*shin.rotation;
            Foot.rotation = ankle;
        }
    }
}
