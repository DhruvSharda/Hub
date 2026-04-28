using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class TilePlacer : MonoBehaviour
{
    public Tilemap tilemap;
    public GameObject tilePrefab;

    public float placeInterval = 0.2f;
    public float deleteInterval = 0.2f; // 🔥 separate control

    public float placeDistance = 1f;

    public Sprite[] ySortSprites;
    public Sprite[] fixedSprites;

    private float placeTimer;
    private float deleteTimer;

    private Rigidbody2D rb;
    private SpriteRenderer sr;

    private Vector2 lastDir = Vector2.up;

    private Dictionary<Vector3Int, GameObject> placedTiles = new Dictionary<Vector3Int, GameObject>();

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // 🔹 Direction tracking
        if (rb.linearVelocity != Vector2.zero)
        {
            Vector2 v = rb.linearVelocity;

            if (Mathf.Abs(v.x) > Mathf.Abs(v.y))
                lastDir = new Vector2(Mathf.Sign(v.x), 0);
            else
                lastDir = new Vector2(0, Mathf.Sign(v.y));
        }

        bool placing =
            Keyboard.current.gKey.isPressed ||
            (Gamepad.current != null && Gamepad.current.bButton.isPressed);

        bool deleting =
            Keyboard.current.fKey.isPressed ||
            (Gamepad.current != null && Gamepad.current.yButton.isPressed);

        placeTimer -= Time.deltaTime;
        deleteTimer -= Time.deltaTime;

        // 🔥 HOLD PLACE
        if (placing && placeTimer <= 0f)
        {
            PlaceTile();
            placeTimer = placeInterval;
        }

        // 🔥 HOLD DELETE
        if (deleting && deleteTimer <= 0f)
        {
            DeleteTile();
            deleteTimer = deleteInterval;
        }
    }

    void PlaceTile()
    {
        if (Mystery.currentSprite == null)
            return;

        Vector3 feetPos = new Vector3(transform.position.x, sr.bounds.min.y, transform.position.z);
        Vector3 targetPos = feetPos + (Vector3)lastDir * placeDistance;

        Vector3Int cellPos = tilemap.WorldToCell(targetPos);
        Vector3 cellCenter = tilemap.GetCellCenterWorld(cellPos);

        if (placedTiles.ContainsKey(cellPos))
            return;

        GameObject obj = Instantiate(tilePrefab, cellCenter, Quaternion.identity);

        SpriteRenderer objSR = obj.GetComponent<SpriteRenderer>();
        objSR.sprite = Mystery.currentSprite;

        Sorting sorting = obj.GetComponent<Sorting>();

        if (sorting != null)
        {
            if (IsInArray(Mystery.currentSprite, ySortSprites))
                sorting.SetSortingOffset(0);
            else if (IsInArray(Mystery.currentSprite, fixedSprites))
                sorting.SetSortingOffset(-2000);
        }

        placedTiles[cellPos] = obj;
    }

    void DeleteTile()
    {
        Vector3 feetPos = new Vector3(transform.position.x, sr.bounds.min.y, transform.position.z);
        Vector3 targetPos = feetPos + (Vector3)lastDir * placeDistance;

        Vector3Int cellPos = tilemap.WorldToCell(targetPos);

        if (placedTiles.TryGetValue(cellPos, out GameObject obj))
        {
            Destroy(obj);
            placedTiles.Remove(cellPos);
        }
    }

    bool IsInArray(Sprite s, Sprite[] arr)
    {
        foreach (var item in arr)
        {
            if (item == s)
                return true;
        }
        return false;
    }
}