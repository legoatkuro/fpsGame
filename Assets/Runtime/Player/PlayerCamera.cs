using UnityEngine;

public struct CameraInput
{
    public Vector2 Look;
}

public class PlayerCamera : MonoBehaviour
{
    [Range(0.1f, 20f)]
    [SerializeField] private float sensitivity = 2f;
    [Range(0f, 90f)]
    [SerializeField] private float maxLookAngle = 85f;
    private const float DEGREES_PER_COUNT = 0.022f;

    private Vector3 _eulerAngles;
    public void Initialize(Transform target)
    {
        transform.position = target.position;
        transform.eulerAngles = _eulerAngles = target.eulerAngles;
    }

    public void UpdateRotation(CameraInput input)
    {
        _eulerAngles += new Vector3(-input.Look.y, input.Look.x) * (DEGREES_PER_COUNT * sensitivity);
        _eulerAngles.x = Mathf.Clamp(_eulerAngles.x, -maxLookAngle, maxLookAngle);
        transform.eulerAngles = _eulerAngles;
    }
    public void UpdatePosition(Transform target)
    {
        transform.position = target.position;
    }
}