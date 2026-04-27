using UnityEngine;

public class Sorting : MonoBehaviour
{
    private SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void LateUpdate()
    {
        // Multiply for precision (important)
        sr.sortingOrder = Mathf.RoundToInt(-transform.position.y * 100);
    }
}