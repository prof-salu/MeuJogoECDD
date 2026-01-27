using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Diamante : MonoBehaviour
{
    //Adcionar as fases em File/Build Profile
    //indice/posicao da fase na lista de cenas.
    public int numeroFase = 0;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            StartCoroutine(ProximaFase());
        }
    }

    IEnumerator ProximaFase()
    {
        //Altera a fisica e animações
        //Diminui a velocidade do jogo
        //timeScale = 0 --> Jogo congelado
        //timeScale = 1 --> velocidade normal
        Time.timeScale = 0;
        //WaitForSecondsRealtime --> nao é afetado pelo timeScale
        yield return new WaitForSecondsRealtime(2.5f);
        //Retorna a velocidade normal do jogo
        Time.timeScale = 1;

        SceneManager.LoadScene(numeroFase);
    }
}
