using UnityEngine;

public class InimigoTurnos : MonoBehaviour
{
    public string nomeInimigo;
    //Armazena a aparencia do inimigo
    public GameObject prefabInimigo;
    //Texto que inicia o combate
    public GameObject avisoUI;
    //Verifica se o player esta perto
    private bool playerPerto;

    public GameObject visaoInimigo;

    private void Start()
    {
        //desliga o texto se começar como ligado
        if (avisoUI)
        {
            //O texto começa desligado
            avisoUI.SetActive(false);
        }
    }

    public void DesligaVisaoInimigo()
    {
        visaoInimigo.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerPerto = true;
            if (avisoUI)
            {
                avisoUI.SetActive(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerPerto = false;
            if (avisoUI)
            {
                avisoUI.SetActive(false);
            }
        }
    }

    private void Update()
    {
        if (playerPerto && Input.GetKeyDown(KeyCode.E))
        {
            if (avisoUI)
            {
                avisoUI.SetActive(false);

                Debug.Log("Inicia o combate!");
                SistemaBatalha.Instancia.IniciarCombate(gameObject, prefabInimigo);
            }
        }
    }
}