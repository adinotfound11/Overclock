using System.Collections;
using UnityEngine;

// leaves fading copies of the player behind while dashing
public class DashTrail : MonoBehaviour
{
    public float interval = 0.02f; // seconds between copies
    public float fadeTime = 0.2f;  // seconds for a copy to fade out

    private PlayerMovement movement;
    private SpriteRenderer sprite;
    private float nextCopyTime;

    void Start()
    {
        movement = GetComponent<PlayerMovement>();
        sprite = GetComponent<SpriteRenderer>();
    }

    void LateUpdate()
    {
        if (movement.IsDashing() && Time.time >= nextCopyTime)
        {
            StartCoroutine(FadingCopy());
            nextCopyTime = Time.time + interval;
        }
    }

    IEnumerator FadingCopy()
    {
        SpriteRenderer copy = new GameObject("Dash Ghost").AddComponent<SpriteRenderer>();
        copy.sprite = sprite.sprite;
        copy.sharedMaterial = sprite.sharedMaterial;
        copy.sortingOrder = sprite.sortingOrder - 1;
        copy.transform.SetPositionAndRotation(transform.position, transform.rotation);
        copy.transform.localScale = transform.lossyScale;
        Destroy(copy.gameObject, fadeTime);

        float startTime = Time.time;
        while (copy != null)
        {
            Color color = sprite.color;
            color.a = 0.5f * (1 - (Time.time - startTime) / fadeTime);
            copy.color = color;
            yield return null;
        }
    }
}
