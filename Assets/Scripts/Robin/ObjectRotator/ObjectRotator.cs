using System.Collections;
using UnityEngine;

public class ObjectRotator : MonoBehaviour
{
    public enum RotationMode
    {
        SmoothRotate,
        HardRotate
    }

    public enum RotationAxis
    {
        X,
        Y,
        Z
    }

    [Header("Mode")]
    [SerializeField] private RotationMode rotationMode = RotationMode.SmoothRotate;

    [Header("Rotation Settings")]
    [SerializeField] private RotationAxis axis = RotationAxis.Y;

    [Tooltip("Use 1 for normal direction, -1 for reverse direction.")]
    [SerializeField] private int direction = 1;

    [Tooltip("SmoothRotate speed in degrees per second.")]
    [SerializeField] private float speed = 90f;

    [Header("Random Start Rotation")]
    [SerializeField] private bool randomizeStartRotation = true;

    [Header("Random Direction")]
    [SerializeField] private bool randomizeDirection = false;

    [Header("Hard Rotate")]
    [Tooltip("The base facing rotation used for hard snapping.")]
    [SerializeField] private Vector3 hardStartFacingEuler;

    [Tooltip("If true, the script captures the object's starting local rotation as the Hard Rotate facing start.")]
    [SerializeField] private bool useCurrentRotationAsHardStart = true;

    [Tooltip("Randomly flips the hard start Y value. Example: Y 90 can become -90.")]
    [SerializeField] private bool randomizeHardStartYSign = false;

    [Tooltip("Angle added every snap. Example: 180 = flip back and forth.")]
    [SerializeField] private float snapAngle = 180f;

    [Tooltip("Wait time between each hard snap.")]
    [SerializeField] private float waitBetweenSnaps = 2f;

    [Tooltip("How long the fast rotation takes when snapping.")]
    [SerializeField] private float snapRotateDuration = 0.12f;

    [Header("Hard Rotate Pre-Vibration")]
    [Tooltip("Small shake before the snap rotation starts.")]
    [SerializeField] private float preVibrateDuration = 0.12f;

    [Tooltip("How much the object vibrates in degrees before snapping.")]
    [SerializeField] private float preVibrateAngle = 4f;

    [Tooltip("How fast the vibration moves.")]
    [SerializeField] private float preVibrateFrequency = 45f;

    private Coroutine hardRotateRoutine;
    private Quaternion hardStartRotation;
    private int hardStepIndex;

    private void Start()
    {
        direction = randomizeDirection
            ? Random.value < 0.5f ? -1 : 1
            : direction >= 0 ? 1 : -1;

        if (rotationMode == RotationMode.SmoothRotate)
        {
            ApplyRandomStartRotationIfNeeded();
        }

        if (rotationMode == RotationMode.HardRotate)
        {
            SetupHardRotate();
            hardRotateRoutine = StartCoroutine(HardRotateRoutine());
        }
    }

    private void OnDisable()
    {
        if (hardRotateRoutine != null)
        {
            StopCoroutine(hardRotateRoutine);
            hardRotateRoutine = null;
        }
    }

    private void Update()
    {
        if (rotationMode != RotationMode.SmoothRotate)
            return;

        transform.Rotate(GetAxisVector() * direction * speed * Time.deltaTime, Space.Self);
    }

    private void SetupHardRotate()
    {
        if (useCurrentRotationAsHardStart)
            hardStartFacingEuler = transform.localEulerAngles;
        else if (randomizeHardStartYSign)
            hardStartFacingEuler.y = Mathf.Abs(hardStartFacingEuler.y) * (Random.value < 0.5f ? -1f : 1f);

        hardStartRotation = Quaternion.Euler(hardStartFacingEuler);
        transform.localRotation = hardStartRotation;
        hardStepIndex = 0;
    }

    private IEnumerator HardRotateRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(waitBetweenSnaps);

            yield return PreVibrateRoutine();

            hardStepIndex++;

            Quaternion fromRotation = transform.localRotation;

            Quaternion toRotation = hardStartRotation * Quaternion.AngleAxis(
                snapAngle * direction * hardStepIndex,
                GetAxisVector()
            );

            yield return FastRotateRoutine(fromRotation, toRotation);
        }
    }

    private IEnumerator PreVibrateRoutine()
    {
        if (preVibrateDuration <= 0f || preVibrateAngle <= 0f)
            yield break;

        Quaternion baseRotation = transform.localRotation;
        Vector3 axisVector = GetAxisVector();

        for (float timer = 0f; timer < preVibrateDuration; timer += Time.deltaTime)
        {
            float progress = Mathf.Clamp01(timer / preVibrateDuration);
            float damper = 1f - progress;
            float angle = Mathf.Sin(timer * preVibrateFrequency) * preVibrateAngle * damper;

            transform.localRotation = baseRotation * Quaternion.AngleAxis(angle, axisVector);

            yield return null;
        }

        transform.localRotation = baseRotation;
    }

    private IEnumerator FastRotateRoutine(Quaternion fromRotation, Quaternion toRotation)
    {
        if (snapRotateDuration <= 0f)
        {
            transform.localRotation = toRotation;
            yield break;
        }

        for (float timer = 0f; timer < snapRotateDuration; timer += Time.deltaTime)
        {
            float t = Mathf.Clamp01(timer / snapRotateDuration);
            t = 1f - Mathf.Pow(1f - t, 3f);

            transform.localRotation = Quaternion.Slerp(fromRotation, toRotation, t);

            yield return null;
        }

        transform.localRotation = toRotation;
    }

    private void ApplyRandomStartRotationIfNeeded()
    {
        if (!randomizeStartRotation)
            return;

        Vector3 euler = transform.localEulerAngles;

        switch (axis)
        {
            case RotationAxis.X:
                euler.x = Random.Range(0f, 360f);
                break;

            case RotationAxis.Y:
                euler.y = Random.Range(0f, 360f);
                break;

            case RotationAxis.Z:
                euler.z = Random.Range(0f, 360f);
                break;
        }

        transform.localEulerAngles = euler;
    }

    private Vector3 GetAxisVector()
    {
        return axis switch
        {
            RotationAxis.X => Vector3.right,
            RotationAxis.Y => Vector3.up,
            RotationAxis.Z => Vector3.forward,
            _ => Vector3.up
        };
    }
}