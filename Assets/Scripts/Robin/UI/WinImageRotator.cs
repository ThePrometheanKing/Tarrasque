using UnityEngine;

public class WinImageRotator : MonoBehaviour
{
    public enum RotationAxis
    {
        X,
        Y,
        Z
    }

    public enum RotationDirection
    {
        Positive,
        Negative
    }

    [Header("Rotation Settings")]
    [SerializeField] private RotationAxis axis = RotationAxis.Z;
    [SerializeField] private RotationDirection direction = RotationDirection.Positive;
    [SerializeField] private float rotationSpeed = 90f;

    private void Update()
    {
        float dir = direction == RotationDirection.Positive ? 1f : -1f;
        Vector3 rotationAxis = GetAxisVector(axis);

        transform.Rotate(rotationAxis * rotationSpeed * dir * Time.deltaTime);
    }

    private Vector3 GetAxisVector(RotationAxis selectedAxis)
    {
        switch (selectedAxis)
        {
            case RotationAxis.X: return Vector3.right;
            case RotationAxis.Y: return Vector3.up;
            case RotationAxis.Z: return Vector3.forward;
            default: return Vector3.forward;
        }
    }
}