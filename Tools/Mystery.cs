using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Mystery : MonoBehaviour
{
    public static Sprite currentSprite;

    public Image displayImage;
    public Sprite[] possibleSprites;

    void OnTriggerEnter2D(Collider2D other)
    {
        int index = Random.Range(0, possibleSprites.Length);
        Sprite picked = possibleSprites[index];

        displayImage.sprite = picked;
        displayImage.gameObject.SetActive(true);

        currentSprite = picked;

        StartCoroutine(Respawn());
    }

    IEnumerator Respawn()
    {
        GetComponent<SpriteRenderer>().enabled = false;
        GetComponent<Collider2D>().enabled = false;

        yield return new WaitForSeconds(4f);

        GetComponent<SpriteRenderer>().enabled = true;
        GetComponent<Collider2D>().enabled = true;
    }
}