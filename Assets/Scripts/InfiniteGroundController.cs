using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class InfiniteGroundController : MonoBehaviour
{
    [Header("地板來源")]
    [SerializeField] private GameObject groundTilePrefab;
    [SerializeField] private Transform playerTransform;

    [Header("地板排列")]
    [SerializeField] private Vector2 tileWorldSize = new Vector2(10f, 10f);
    [SerializeField, Min(1)] private int visibleRadius = 2;

    private readonly Dictionary<Vector2Int, GameObject> activeTiles =
        new Dictionary<Vector2Int, GameObject>();
    private readonly Queue<GameObject> inactiveTiles = new Queue<GameObject>();
    private readonly List<Vector2Int> keysToRemove = new List<Vector2Int>();
    private Vector2Int currentCell;
    private bool initialized;

    private void Start()
    {
        if (groundTilePrefab == null)
        {
            Debug.LogError("InfiniteGroundController 尚未指定 Ground Tile Prefab。", this);
            enabled = false;
            return;
        }

        if (playerTransform == null && GameManager.Instance != null)
        {
            PlayerUnit player = GameManager.Instance.GetPlayer();
            if (player != null)
            {
                playerTransform = player.Transform;
            }
        }

        if (playerTransform == null)
        {
            Debug.LogError("InfiniteGroundController 尚未指定 Player Transform。", this);
            enabled = false;
            return;
        }

        tileWorldSize.x = Mathf.Max(0.01f, tileWorldSize.x);
        tileWorldSize.y = Mathf.Max(0.01f, tileWorldSize.y);
        RefreshGround(true);
    }

    private void Update()
    {
        RefreshGround(false);
    }

    public bool TryGetActiveGroundBounds(out Bounds bounds)
    {
        if (!initialized)
        {
            bounds = default;
            return false;
        }

        float width = (visibleRadius * 2 + 1) * tileWorldSize.x;
        float height = (visibleRadius * 2 + 1) * tileWorldSize.y;
        Vector3 center = new Vector3(
            transform.position.x + currentCell.x * tileWorldSize.x,
            transform.position.y + currentCell.y * tileWorldSize.y,
            transform.position.z);
        bounds = new Bounds(center, new Vector3(width, height, 0f));
        return true;
    }

    private void RefreshGround(bool force)
    {
        if (playerTransform == null)
        {
            return;
        }

        Vector3 offset = playerTransform.position - transform.position;
        Vector2Int playerCell = new Vector2Int(
            Mathf.FloorToInt((offset.x + tileWorldSize.x * 0.5f) / tileWorldSize.x),
            Mathf.FloorToInt((offset.y + tileWorldSize.y * 0.5f) / tileWorldSize.y));

        if (!force && initialized && currentCell == playerCell)
        {
            return;
        }

        currentCell = playerCell;
        initialized = true;
        keysToRemove.Clear();
        foreach (KeyValuePair<Vector2Int, GameObject> item in activeTiles)
        {
            if (Mathf.Abs(item.Key.x - currentCell.x) > visibleRadius ||
                Mathf.Abs(item.Key.y - currentCell.y) > visibleRadius)
            {
                keysToRemove.Add(item.Key);
            }
        }

        foreach (Vector2Int key in keysToRemove)
        {
            GameObject tile = activeTiles[key];
            activeTiles.Remove(key);
            tile.SetActive(false);
            inactiveTiles.Enqueue(tile);
        }

        for (int y = -visibleRadius; y <= visibleRadius; y++)
        {
            for (int x = -visibleRadius; x <= visibleRadius; x++)
            {
                Vector2Int cell = currentCell + new Vector2Int(x, y);
                if (activeTiles.ContainsKey(cell))
                {
                    continue;
                }

                GameObject tile = inactiveTiles.Count > 0
                    ? inactiveTiles.Dequeue()
                    : Instantiate(groundTilePrefab, transform);
                tile.transform.position = new Vector3(
                    transform.position.x + cell.x * tileWorldSize.x,
                    transform.position.y + cell.y * tileWorldSize.y,
                    transform.position.z);
                tile.SetActive(true);
                activeTiles.Add(cell, tile);
            }
        }
    }
}
