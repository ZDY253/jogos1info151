using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Acrescenta, por codigo, itens extras as fases ja existentes:
/// plataformas que caem nas fases 1 e 2.
/// Assim nao e preciso regerar nem editar as cenas.
/// </summary>
public static class LevelExtras
{
    // Indices (da esquerda para a direita) das plataformas que caem em cada fase.
    private static readonly Dictionary<int, int[]> FallingByLevel = new Dictionary<int, int[]>
    {
        { 1, new[] { 2, 4 } },
        { 2, new[] { 2, 4, 6 } }
    };

    public static void Setup(LevelConfig config)
    {
        List<BoxCollider2D> platforms = Object.FindObjectsByType<BoxCollider2D>(FindObjectsSortMode.None)
            .Where(c => c.gameObject.name == "Plataforma")
            .OrderBy(c => c.bounds.center.x)
            .ToList();

        if (platforms.Count < 3)
            return;

        if (!FallingByLevel.TryGetValue(config.levelNumber, out int[] falling))
            return;

        foreach (int index in falling)
        {
            if (index < 1 || index >= platforms.Count - 1)
                continue;

            MakeFalling(platforms[index]);
        }
    }

    private static void MakeFalling(BoxCollider2D platform)
    {
        Bounds b = platform.bounds;

        // Espinhos e moedas que estao em cima caem junto com a plataforma.
        foreach (Spike spike in Object.FindObjectsByType<Spike>(FindObjectsSortMode.None))
            AttachIfOn(spike.transform, platform.transform, b);

        foreach (coincontroller coin in Object.FindObjectsByType<coincontroller>(FindObjectsSortMode.None))
            AttachIfOn(coin.transform, platform.transform, b);

        platform.gameObject.AddComponent<FallingPlatform>();
    }

    private static void AttachIfOn(Transform item, Transform platform, Bounds b)
    {
        Vector3 p = item.position;

        if (p.x >= b.min.x && p.x <= b.max.x && p.y >= b.max.y - 0.5f && p.y <= b.max.y + 3f)
            item.SetParent(platform, true);
    }
}
