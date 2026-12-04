using UnityEngine;

/// <summary>
/// Plataforma instavel: treme quando o jogador pisa nela e cai logo depois,
/// levando junto os espinhos e moedas que estavam em cima.
/// </summary>
public class FallingPlatform : MonoBehaviour
{
    public float delay = 2f;

    private Collider2D platformCollider;
    private SpriteRenderer[] renderers;
    private Color[] originalColors;
    private Vector3 startPosition;
    private float timer;
    private float fallSpeed;
    private bool triggered;

    private void Awake()
    {
        platformCollider = GetComponent<Collider2D>();
        // So o visual da propria plataforma (espinhos e moedas em cima podem ser destruidos).
        var own = new System.Collections.Generic.List<SpriteRenderer>();

        foreach (SpriteRenderer r in GetComponentsInChildren<SpriteRenderer>())
        {
            if (r.GetComponent<Spike>() == null && r.GetComponent<coincontroller>() == null)
                own.Add(r);
        }

        renderers = own.ToArray();
        originalColors = new Color[renderers.Length];

        for (int i = 0; i < renderers.Length; i++)
            originalColors[i] = renderers[i].color;

        startPosition = transform.position;
    }

    private void Update()
    {
        if (!triggered)
        {
            if (PlayerOnTop())
                triggered = true;

            return;
        }

        timer += Time.deltaTime;

        if (timer < delay)
        {
            // Aviso: treme e fica avermelhada.
            float shake = Mathf.Sin(timer * 60f) * 0.06f;
            transform.position = startPosition + new Vector3(shake, 0f, 0f);

            float t = timer / delay;
            for (int i = 0; i < renderers.Length; i++)
                renderers[i].color = Color.Lerp(originalColors[i], new Color(1f, 0.35f, 0.3f), t);

            return;
        }

        fallSpeed += 30f * Time.deltaTime;
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;

        if (timer > delay + 4f)
            Destroy(gameObject);
    }

    private bool PlayerOnTop()
    {
        PlayerHealth health = PlayerHealth.Current;
        if (health == null || health.IsDead || platformCollider == null)
            return false;

        PlatformController player = health.GetComponent<PlatformController>();
        if (player == null || !player.IsGrounded)
            return false;

        Bounds b = platformCollider.bounds;
        Vector3 p = health.transform.position;

        return p.x > b.min.x - 0.2f && p.x < b.max.x + 0.2f &&
               p.y > b.max.y && p.y < b.max.y + 3f;
    }
}
