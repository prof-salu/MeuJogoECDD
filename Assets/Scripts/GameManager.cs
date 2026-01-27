using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instancia;

    public GameObject telaGameOver;

    private void Awake()
    {
        instancia = this;
    }

    public void GameOVer()
    {
        if (telaGameOver)
        {
            telaGameOver.SetActive(true);
        }
    }

    public void ReiniciarJogo()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Sair()
    {
        Application.Quit();
    }
}
