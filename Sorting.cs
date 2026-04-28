using UnityEngine;

public class Sorting : MonoBehaviour
{
    private SpriteRenderer sr;

    private int offset = 0;   // 🔥 replaces fixedOrder
    public int multiplier = 10; // keep small to avoid limits

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void SetSortingOffset(int value)
    {
        offset = value;
    }

    void LateUpdate()
    {
        float bottomY = sr.bounds.min.y;
        sr.sortingOrder = Mathf.RoundToInt(-bottomY * multiplier) + offset;
    }
}