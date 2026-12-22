using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public float smoothTime = 0.08f;
    public float maxLookAhead = 1.5f;

    private Camera cam;
    private Rigidbody2D playerBody;
    private Vector3 velocity;
    private Vector3 followPosition;
    private float shakeTimer;
    private float shakeDuration;
    private float shakeStrength;

    void Start()
    {
        cam = GetComponent<Camera>();
        playerBody = player.GetComponent<Rigidbody2D>();
        followPosition = transform.position;
    }

    void LateUpdate()
    {
        int zoom = Mathf.Max(1, Screen.height / 108);
        cam.orthographicSize = Screen.height / 2f / (12 * zoom);

        if (player != null)
        {
            Vector3 lookAhead = Vector2.ClampMagnitude(playerBody.linearVelocity * smoothTime, maxLookAhead);
            Vector3 target = player.position + lookAhead;
            target.z = transform.position.z;
            followPosition = Vector3.SmoothDamp(followPosition, target, ref velocity, smoothTime);
        }

        Vector3 shake = Vector3.zero;
        if (shakeTimer > 0)
        {
            shakeTimer -= Time.unscaledDeltaTime;
            shake = Random.insideUnitCircle * shakeStrength * (shakeTimer / shakeDuration);
        }
        transform.position = followPosition + shake;
    }

    public void Shake(float strength, float duration)
    {
        shakeStrength = strength;
        shakeDuration = duration;
        shakeTimer = duration;
    }
}
