using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    //Nome da cena inicial do jogo
    public string nomeCenaInicial = "MundoAberto";

    public void Jogar()
    {
        SceneManager.LoadScene(nomeCenaInicial);
    }

    public void Sair()
    {
        //So funciona no BUILD FINAL do jogo!!!
        Application.Quit();
    }
}
