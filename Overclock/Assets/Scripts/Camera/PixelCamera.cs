using UnityEngine;
using UnityEngine.UI;

// Makes the game look pixelated but still scroll smoothly.
// The world is drawn into a tiny texture, and that texture is stretched over the screen.
// CameraFollow calls UpdateView() every frame, right after it moves the camera.
public class PixelCamera : MonoBehaviour
{
    public int pixelsPerUnit = 24;
    public int viewHeight = 216; // the screen is at least this many pixels tall

    private Camera cam;
    private RawImage screen;
    private RenderTexture texture;

    void Start()
    {
        cam = GetComponent<Camera>();

        // an empty camera, because something has to draw to the screen or the UI won't show
        GameObject screenCameraObject = new GameObject("Screen Camera");
        Camera screenCamera = screenCameraObject.AddComponent<Camera>();
        screenCamera.cullingMask = 0;
        screenCamera.clearFlags = CameraClearFlags.SolidColor;
        screenCamera.backgroundColor = Color.black;
        screenCamera.depth = cam.depth + 1;

        // a UI image that shows the world, behind any other UI
        GameObject canvasObject = new GameObject("Pixel Screen");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = -1000;

        GameObject imageObject = new GameObject("World Image");
        imageObject.transform.SetParent(canvasObject.transform, false);
        screen = imageObject.AddComponent<RawImage>();
    }

    public void UpdateView()
    {
        // how many times bigger each pixel gets drawn
        int zoom = Screen.height / viewHeight;
        if (zoom < 1)
        {
            zoom = 1;
        }

        // texture size: the whole screen plus a few spare pixels around the edges
        // (odd numbers keep the grid lines exactly 1 pixel wide)
        int width = Screen.width / zoom + 3;
        int height = Screen.height / zoom + 3;
        if (width % 2 == 0) width = width + 1;
        if (height % 2 == 0) height = height + 1;

        // make the texture at the start, and again if the window size changes
        if (texture == null || texture.width != width || texture.height != height)
        {
            if (texture != null) Destroy(texture);

            texture = new RenderTexture(width, height, 24);
            texture.filterMode = FilterMode.Point;
            cam.targetTexture = texture;
            cam.orthographicSize = height / 2f / pixelsPerUnit;
            screen.texture = texture;
        }

        // round the camera position to the nearest pixel
        float snappedX = Mathf.Round(transform.position.x * pixelsPerUnit) / pixelsPerUnit;
        float snappedY = Mathf.Round(transform.position.y * pixelsPerUnit) / pixelsPerUnit;

        // draw the world from the rounded position (this doesn't actually move the camera)
        Vector3 snappedPosition = new Vector3(snappedX, snappedY, transform.position.z);
        cam.worldToCameraMatrix = Matrix4x4.TRS(snappedPosition, Quaternion.identity, new Vector3(1, 1, -1)).inverse;

        // then shift the picture by the bit we rounded off, so scrolling stays smooth
        float offsetX = (snappedX - transform.position.x) * pixelsPerUnit * zoom;
        float offsetY = (snappedY - transform.position.y) * pixelsPerUnit * zoom;
        screen.rectTransform.sizeDelta = new Vector2(width * zoom, height * zoom);
        screen.rectTransform.anchoredPosition = new Vector2(offsetX, offsetY);
    }
}
