using UnityEngine;

public class ParedeFalsa : MonoBehaviour
{
    //Tilemap que sera desativado
    public GameObject paredeVisual;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            //Desativa o tilemap
            paredeVisual.SetActive(false);
            //Desativa o trigger
            gameObject.SetActive(false);
        }
    }
}
