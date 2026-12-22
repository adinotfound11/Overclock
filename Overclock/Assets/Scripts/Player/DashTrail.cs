using System.Collections;
using UnityEngine;

public class DashTrail : MonoBehaviour
{
    public float interval = 0.02f;
    public float fadeTime = 0.2f;

    private PlayerMovement movement;
    private Overclock overclock;
    private SpriteRenderer sprite;
    private Rigidbody2D rb;
    private float nextCopyTime;

    void Start()
    {
        movement = GetComponent<PlayerMovement>();
        overclock = GetComponent<Overclock>();
        sprite = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }

    void LateUpdate()
    {
        bool boosting = overclock.IsActive() && rb.linearVelocity.magnitude > 1;
        if ((movement.IsDashing() || boosting) && Time.time >= nextCopyTime)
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
        copy.transform.position = transform.position;
        copy.transform.localScale = transform.lossyScale;
        Destroy(copy.gameObject, fadeTime);

        float alpha = 0.5f;
        while (copy != null)
        {
            copy.color = new Color(1, 1, 1, alpha);
            alpha -= 0.5f * Time.deltaTime / fadeTime;
            yield return null;
        }
    }
}
