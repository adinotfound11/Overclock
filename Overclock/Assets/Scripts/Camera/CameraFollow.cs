using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public float smoothTime = 0.15f;
    public float maxLookAhead = 1.5f;

    private Vector3 velocity = Vector3.zero;
    private Rigidbody2D playerBody;
    private PixelCamera pixelCamera;

    void Start()
    {
        playerBody = player.GetComponent<Rigidbody2D>();
        pixelCamera = GetComponent<PixelCamera>();
    }

    void LateUpdate()
    {
        if (player != null)
        {
            // look a bit ahead of where the player is going, so the camera doesn't lag behind
            Vector2 lookAhead = Vector2.ClampMagnitude(playerBody.linearVelocity * smoothTime, maxLookAhead);

            Vector3 targetPosition = new Vector3(
                player.position.x + lookAhead.x,
                player.position.y + lookAhead.y,
                transform.position.z
            );

            transform.position = Vector3.SmoothDamp(
                transform.position,
                targetPosition,
                ref velocity,
                smoothTime
            );
        }

        // the camera has moved, so update the pixel view
        if (pixelCamera != null)
        {
            pixelCamera.UpdateView();
        }
    }
}
