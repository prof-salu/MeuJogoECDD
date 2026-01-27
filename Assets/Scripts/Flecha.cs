using UnityEngine;

public class Flecha : MonoBehaviour
{
    public float velocidade = 10;
    public int dano = 10;
    public float tempoVida = 2f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Destroi a flecha apos 2 segundos
        Destroy(gameObject, tempoVida);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Paredes"))
        {
            Destroy(gameObject);//Caso a flecha acerte uma parede, ela sera destruida
        }
        else if (collision.gameObject.CompareTag("Inimigo"))
        {
            //Caso acerte um inimigo, aplica o dano
            AtributosUnidadeEmTempoReal atributos = collision.GetComponent<AtributosUnidadeEmTempoReal>();
            atributos.ReceberDano(dano);
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        transform.Translate(Vector3.right * velocidade * Time.deltaTime);
    }
}