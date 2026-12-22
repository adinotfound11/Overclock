using UnityEngine;

// follows the player, can shake, and zooms so the pixel art stays sharp
public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public float smoothTime = 0.08f;
    public float maxLookAhead = 1.5f;

    private Camera cam;
    private Rigidbody2D playerBody;
    private Vector3 velocity;
    private Vector3 followPosition; // where the camera would be without shaking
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
        // sprites have 12 pixels per unit, zoom so each one is a whole number of screen pixels
        int zoom = Mathf.Max(1, Screen.height / 108);
        cam.orthographicSize = Screen.height / 2f / (12 * zoom);

        if (player != null)
        {
            // look a bit ahead of where the player is going
            Vector3 lookAhead = Vector2.ClampMagnitude(playerBody.linearVelocity * smoothTime, maxLookAhead);
            Vector3 target = player.position + lookAhead;
            target.z = transform.position.z;
            followPosition = Vector3.SmoothDamp(followPosition, target, ref velocity, smoothTime);
        }

        // the shake gets weaker until it stops (unscaled time so it stops when the game is frozen too)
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
