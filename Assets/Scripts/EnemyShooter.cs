using UnityEngine;

/// <summary>
/// Inimigo parado que atira no jogador quando ele se aproxima.
/// </summary>
public class EnemyShooter : MonoBehaviour
{
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float range = 16f;
    [SerializeField] private float cooldown = 1.7f;
    [SerializeField] private float aimHeight = 1.2f;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float telegraphTime = 0.45f;

    private Transform player;
    private float nextShot;

    private void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;

        nextShot = Time.time + cooldown;
    }

    private void Update()
    {
        if (player == null)
            return;

        // O Quincy sempre olha para o lado em que o personagem esta.
        bool playerOnRight = player.position.x >= transform.position.x;

        if (spriteRenderer != null)
            spriteRenderer.flipX = !playerOnRight;

        // O ponto de tiro acompanha a virada, para a flecha sair do lado certo.
        if (firePoint != null)
        {
            Vector3 local = firePoint.localPosition;
            local.x = Mathf.Abs(local.x) * (playerOnRight ? 1f : -1f);
            firePoint.localPosition = local;
        }

        if (projectilePrefab == null)
            return;

        if (GameManager.Instance != null && (GameManager.Instance.IsGameOver || GameManager.Instance.IsLevelComplete))
            return;

        Vector2 origin = firePoint != null ? firePoint.position : transform.position;
        Vector2 target = (Vector2)player.position + Vector2.up * aimHeight;
        Vector2 direction = target - origin;

        // Fora de alcance: volta ao normal e nao atira. Ao entrar no alcance,
        // sempre ha um tempo de aviso antes do primeiro tiro.
        if (direction.magnitude > range)
        {
            if (spriteRenderer != null)
                spriteRenderer.color = Color.white;

            nextShot = Mathf.Max(nextShot, Time.time + telegraphTime + 0.4f);
            return;
        }

        float remaining = nextShot - Time.time;

        if (remaining > 0f)
        {
            // Aviso: pisca em vermelho pouco antes de atirar.
            if (spriteRenderer != null)
            {
                bool warning = remaining <= telegraphTime && Mathf.Repeat(Time.time * 12f, 1f) < 0.5f;
                spriteRenderer.color = warning ? new Color(1f, 0.4f, 0.4f) : Color.white;
            }

            return;
        }

        if (spriteRenderer != null)
            spriteRenderer.color = Color.white;

        nextShot = Time.time + cooldown;

        GameObject projectile = Instantiate(projectilePrefab, origin, Quaternion.identity);
        EnemyProjectile script = projectile.GetComponent<EnemyProjectile>();

        if (script != null)
            script.Launch(direction);
    }
}
