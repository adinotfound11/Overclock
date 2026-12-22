using UnityEngine;
using UnityEngine.Rendering;

public class RetroScreen : MonoBehaviour
{
    public Transform player;
    public float glitchTime = 0.3f;

    private Camera cam;
    private Vector3 playerOnScreen;
    private float glitchTimer;

    void OnEnable()
    {
        cam = GetComponent<Camera>();
        RenderPipelineManager.beginCameraRendering += BeforeCameraDraws;
    }

    void OnDisable()
    {
        RenderPipelineManager.beginCameraRendering -= BeforeCameraDraws;
        Shader.SetGlobalVector("_RetroGrid", Vector4.zero);
    }

    public void Glitch()
    {
        glitchTimer = glitchTime;
    }

    void Update()
    {
        glitchTimer -= Time.unscaledDeltaTime;
    }

    void BeforeCameraDraws(ScriptableRenderContext context, Camera camera)
    {
        Vector4 grid = Vector4.zero;
        if (camera == cam)
        {
            if (player != null) playerOnScreen = cam.WorldToScreenPoint(player.position);
            int pixelSize = Mathf.Max(1, Screen.height / 108);
            grid = new Vector4(pixelSize, playerOnScreen.x, playerOnScreen.y, Mathf.Max(0, glitchTimer / glitchTime));
        }
        Shader.SetGlobalVector("_RetroGrid", grid);
    }
}
