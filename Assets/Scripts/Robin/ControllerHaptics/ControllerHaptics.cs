using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;

public class ControllerHaptics : MonoBehaviour
{
    [System.Serializable]
    private struct Pulse
    {
        [Range(0f, 1f)] public float low;
        [Range(0f, 1f)] public float high;
        public float duration;
        public float cooldown;
    }

    private static readonly List<ControllerHaptics> Active = new();
    private static FieldInfo rotatorModeField;
    private static LayerMask catapultGroundMask;
    private static float nextCatapultScan;
    private static float nextRotatorScan;

    [Header("References")]
    [SerializeField] private PlayerData playerData;
    [SerializeField] private PartyController partyController;
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private PartyHarpoon partyHarpoon;

    [Header("Local Gameplay")]
    [SerializeField] private string galopActionName = "Accelerate";
    [SerializeField] private Pulse galop = new() { low = 0.12f, high = 0.28f, duration = 0.06f, cooldown = 0.05f };
    [SerializeField] private Pulse death = new() { low = 0.9f, high = 1f, duration = 0.35f };
    [SerializeField] private Pulse grab = new() { low = 0.45f, high = 0.75f, duration = 0.12f };
    [SerializeField] private Pulse grabbed = new() { low = 0.15f, high = 0.35f, duration = 0.08f, cooldown = 0.35f };
    [SerializeField] private Pulse playerHit = new() { low = 0.35f, high = 0.6f, duration = 0.12f, cooldown = 0.15f };
    [SerializeField] private Pulse harpoonHit = new() { low = 0.2f, high = 0.5f, duration = 0.1f, cooldown = 0.15f };

    [Header("Global Gameplay")]
    [SerializeField] private LayerMask catapultGroundLayer;
    [SerializeField] private Pulse catapultHit = new() { low = 0.75f, high = 1f, duration = 0.25f };
    [SerializeField] private Pulse hardRotator = new() { low = 0.35f, high = 0.75f, duration = 0.12f };

    [Header("Scan")]
    [SerializeField] private float catapultScanInterval = 0.5f;
    [SerializeField] private float hardRotatorScanInterval = 0.75f;

    private bool wasDead;
    private bool wasGrabbed;

    private float nextGalop;
    private float nextPlayerHit;
    private float nextHarpoonHit;

    private InputAction galopAction;
    private Coroutine rumbleRoutine;
    private Coroutine grabbedRoutine;

    private void Awake()
    {
        playerData ??= GetComponent<PlayerData>();
        partyController ??= GetComponent<PartyController>();
        playerInput ??= GetComponent<PlayerInput>();

        if (partyHarpoon == null && playerData != null)
            partyHarpoon = playerData.GetPartyHarpoon();

        if (catapultGroundLayer.value != 0)
            catapultGroundMask = catapultGroundLayer;

        rotatorModeField ??= typeof(ObjectRotator).GetField("rotationMode", BindingFlags.Instance | BindingFlags.NonPublic);

        AddRelay(partyHarpoon != null ? partyHarpoon.gameObject : null, new HarpoonRelay(this));
        ScanCatapults();
        ScanRotators();
    }

    private void OnEnable()
    {
        if (!Active.Contains(this))
            Active.Add(this);

        BindGalop();
    }

    private void Start()
    {
        wasDead = IsDead();
        wasGrabbed = IsGrabbed();
    }

    private void Update()
    {
        TimedScans();

        if (RoundHaptics.IsCountdownActive)
        {
            StopGrabbedPulse();
            wasDead = IsDead();
            wasGrabbed = IsGrabbed();
            return;
        }

        StateHaptics();
    }

    private void OnCollisionEnter(Collision collision)
    {
        TryPlayerHit(collision.collider);
    }

    private void OnTriggerEnter(Collider other)
    {
        TryPlayerHit(other);
    }

    private void StateHaptics()
    {
        bool dead = IsDead();
        bool grabbedNow = IsGrabbed();

        if (!wasDead && dead)
            Rumble(death);

        if (!wasGrabbed && grabbedNow)
        {
            Rumble(grab);
            StartGrabbedPulse();
        }
        else if (wasGrabbed && !grabbedNow)
        {
            StopGrabbedPulse();
            StopRumble();
        }

        wasDead = dead;
        wasGrabbed = grabbedNow;
    }

    private void TryPlayerHit(Collider other)
    {
        if (RoundHaptics.IsCountdownActive || Time.time < nextPlayerHit || !IsDefaultHitObject(other))
            return;

        nextPlayerHit = Time.time + playerHit.cooldown;
        Rumble(playerHit);
    }

    private void BindGalop()
    {
        if (playerInput == null || playerInput.actions == null || string.IsNullOrWhiteSpace(galopActionName))
            return;

        galopAction = playerInput.actions.FindAction(galopActionName, false);

        if (galopAction == null)
            return;

        galopAction.performed -= OnGalop;
        galopAction.performed += OnGalop;
        galopAction.Enable();
    }

    private void OnGalop(InputAction.CallbackContext context)
    {
        if (RoundHaptics.IsCountdownActive || IsDead() || IsGrabbed() || Time.time < nextGalop)
            return;

        nextGalop = Time.time + galop.cooldown;
        Rumble(galop);
    }

    private void TimedScans()
    {
        if (Time.time >= nextCatapultScan)
        {
            nextCatapultScan = Time.time + catapultScanInterval;
            ScanCatapults();
        }

        if (Time.time >= nextRotatorScan)
        {
            nextRotatorScan = Time.time + hardRotatorScanInterval;
            ScanRotators();
        }
    }

    private static void ScanCatapults()
    {
        foreach (CatapultProjectileDownwardForce projectile in FindObjectsByType<CatapultProjectileDownwardForce>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            AddRelay(projectile.gameObject, new CatapultRelay());
    }

    private static void ScanRotators()
    {
        foreach (ObjectRotator rotator in FindObjectsByType<ObjectRotator>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
            AddRelay(rotator.gameObject, new RotatorRelay(rotator));
    }

    private static void AddRelay(GameObject target, HapticRelay relay)
    {
        if (target == null || target.GetComponent<HapticRelayHost>() != null)
            return;

        target.AddComponent<HapticRelayHost>().Init(relay);
    }

    private static void Global(System.Func<ControllerHaptics, Pulse> pulseGetter)
    {
        if (RoundHaptics.IsCountdownActive)
            return;

        for (int i = Active.Count - 1; i >= 0; i--)
        {
            ControllerHaptics haptics = Active[i];

            if (haptics == null || !haptics.isActiveAndEnabled || haptics.playerInput == null || haptics.IsDead() || haptics.GetGamepad() == null)
                continue;

            haptics.Rumble(pulseGetter(haptics));
        }
    }

    private void StartGrabbedPulse()
    {
        if (grabbedRoutine != null)
            StopCoroutine(grabbedRoutine);

        grabbedRoutine = StartCoroutine(GrabbedPulse());
    }

    private IEnumerator GrabbedPulse()
    {
        while (!RoundHaptics.IsCountdownActive && IsGrabbed())
        {
            Rumble(grabbed);
            yield return new WaitForSecondsRealtime(grabbed.cooldown);
        }

        grabbedRoutine = null;
    }

    private bool IsDead()
    {
        return playerData != null && playerData.GetPlayerIsDead();
    }

    private bool IsGrabbed()
    {
        return partyController != null && partyController.GetIsHarpooned();
    }

    private Gamepad GetGamepad()
    {
        if (playerInput == null)
            return null;

        foreach (InputDevice device in playerInput.devices)
        {
            if (device is Gamepad gamepad)
                return gamepad;
        }

        return null;
    }

    private void Rumble(Pulse pulse)
    {
        if (RoundHaptics.IsCountdownActive)
            return;

        Gamepad gamepad = GetGamepad();

        if (gamepad == null)
            return;

        if (rumbleRoutine != null)
            StopCoroutine(rumbleRoutine);

        float delay = RoundHaptics.GetPriorityBufferDelay();
        rumbleRoutine = StartCoroutine(RumbleRoutine(gamepad, pulse, delay));
    }

    private IEnumerator RumbleRoutine(Gamepad gamepad, Pulse pulse, float delay = 0f)
    {
        if (delay > 0f)
            yield return new WaitForSecondsRealtime(delay);

        if (RoundHaptics.IsCountdownActive)
        {
            rumbleRoutine = null;
            yield break;
        }

        gamepad.SetMotorSpeeds(pulse.low, pulse.high);

        yield return new WaitForSecondsRealtime(pulse.duration);

        if (!RoundHaptics.IsCountdownActive && !RoundHaptics.IsPriorityPulseActive)
            gamepad.SetMotorSpeeds(0f, 0f);

        rumbleRoutine = null;
    }

    private void StopGrabbedPulse()
    {
        if (grabbedRoutine != null)
            StopCoroutine(grabbedRoutine);

        grabbedRoutine = null;
    }

    private void StopRumble()
    {
        Gamepad gamepad = GetGamepad();

        if (gamepad != null)
            gamepad.SetMotorSpeeds(0f, 0f);

        if (rumbleRoutine != null)
            StopCoroutine(rumbleRoutine);

        rumbleRoutine = null;
    }

    private void OnDisable()
    {
        Active.Remove(this);

        if (galopAction != null)
            galopAction.performed -= OnGalop;

        StopGrabbedPulse();
        StopRumble();
    }

    private static bool IsDefaultHitObject(Collider other)
    {
        return other != null &&
               (other.CompareTag("Obstacle") || other.GetComponentInParent<BreakableObject>() != null);
    }

    private abstract class HapticRelay
    {
        public virtual void OnEnable(Transform t) { }
        public virtual void Update(Transform t) { }
        public virtual void OnCollisionEnter(Transform t, Collision c) { }
    }

    private class HapticRelayHost : MonoBehaviour
    {
        private HapticRelay relay;

        public void Init(HapticRelay newRelay)
        {
            relay = newRelay;
            relay?.OnEnable(transform);
        }

        private void OnEnable()
        {
            relay?.OnEnable(transform);
        }

        private void Update()
        {
            relay?.Update(transform);
        }

        private void OnCollisionEnter(Collision collision)
        {
            relay?.OnCollisionEnter(transform, collision);
        }
    }

    private class HarpoonRelay : HapticRelay
    {
        private readonly ControllerHaptics owner;

        public HarpoonRelay(ControllerHaptics owner)
        {
            this.owner = owner;
        }

        public override void OnCollisionEnter(Transform t, Collision c)
        {
            if (RoundHaptics.IsCountdownActive || owner == null || t.parent != null || !IsDefaultHitObject(c.collider) || Time.time < owner.nextHarpoonHit)
                return;

            owner.nextHarpoonHit = Time.time + owner.harpoonHit.cooldown;
            owner.Rumble(owner.harpoonHit);
        }
    }

    private class CatapultRelay : HapticRelay
    {
        private bool hit;

        public override void OnEnable(Transform t)
        {
            hit = false;
        }

        public override void OnCollisionEnter(Transform t, Collision c)
        {
            if (RoundHaptics.IsCountdownActive || hit || (catapultGroundMask.value & (1 << c.gameObject.layer)) == 0)
                return;

            hit = true;
            Global(h => h.catapultHit);
        }
    }

    private class RotatorRelay : HapticRelay
    {
        private const float AngleThreshold = 8f;
        private const float Cooldown = 0.35f;

        private readonly ObjectRotator rotator;
        private Quaternion lastRotation;
        private float nextTime;

        public RotatorRelay(ObjectRotator rotator)
        {
            this.rotator = rotator;
        }

        public override void OnEnable(Transform t)
        {
            lastRotation = t.localRotation;
            nextTime = 0f;
        }

        public override void Update(Transform t)
        {
            if (RoundHaptics.IsCountdownActive || rotator == null || !IsHardMode())
                return;

            float delta = Quaternion.Angle(lastRotation, t.localRotation);
            lastRotation = t.localRotation;

            if (delta < AngleThreshold || Time.time < nextTime)
                return;

            nextTime = Time.time + Cooldown;
            Global(h => h.hardRotator);
        }

        private bool IsHardMode()
        {
            return rotatorModeField != null &&
                   rotatorModeField.GetValue(rotator).ToString() == "HardRotate";
        }
    }
}