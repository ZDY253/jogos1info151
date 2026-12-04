using UnityEngine;

/// <summary>
/// Perigo generico de contato: espinhos, inimigos, lava...
/// O motivo da morte pode ser configurado no Inspector.
/// </summary>
public class Spike : MonoBehaviour
{
    [SerializeField] private string deathReason = "";

    private const float HitboxShrinkX = 0.75f;
    private const float HitboxShrinkY = 0.8f;

    private void Awake()
    {
        // Hitbox um pouco menor que o desenho: perigo mais justo.
        foreach (BoxCollider2D box in GetComponents<BoxCollider2D>())
        {
            Vector2 size = box.size;
            Vector2 offset = box.offset;
            box.size = new Vector2(size.x * HitboxShrinkX, size.y * HitboxShrinkY);
            // Mantem a base no mesmo lugar.
            box.offset = new Vector2(offset.x, offset.y - size.y * (1f - HitboxShrinkY) * 0.5f);
        }

        if (string.IsNullOrEmpty(deathReason))
        {
            deathReason = gameObject.CompareTag("Enemy")
                ? "Tocado por um inimigo"
                : "Espinhos";
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryKill(collision.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryKill(other.gameObject);
    }

    private void TryKill(GameObject other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (TryStomp(other))
            return;

        PlayerHealth health = other.GetComponent<PlayerHealth>();
        if (health == null)
            health = other.GetComponentInParent<PlayerHealth>();

        if (health != null)
            health.Kill(deathReason);
    }

    /// <summary>Pular em cima de um inimigo o derrota e quica o jogador.</summary>
    private bool TryStomp(GameObject player)
    {
        if (!gameObject.CompareTag("Enemy"))
            return false;

        Collider2D playerCollider = player.GetComponent<Collider2D>();
        Collider2D enemyCollider = GetComponent<Collider2D>();
        Rigidbody2D playerBody = player.GetComponent<Rigidbody2D>();
        PlatformController controller = player.GetComponent<PlatformController>();

        if (playerCollider == null || enemyCollider == null || playerBody == null || controller == null)
            return false;

        bool fromAbove = playerCollider.bounds.min.y > enemyCollider.bounds.center.y;

        if (!fromAbove || playerBody.linearVelocity.y > 0.5f)
            return false;

        controller.Bounce(10f);
        Destroy(gameObject);
        return true;
    }

    public void SetDeathReason(string reason)
    {
        deathReason = reason;
    }
}
