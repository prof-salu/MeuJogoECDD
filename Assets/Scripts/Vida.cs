using UnityEngine;
using UnityEngine.UI;

public class Vida : MonoBehaviour
{
    // Vida máxima do jogador
    public int vidaMaxima = 100;

    // Vida atual do jogador
    public int vidaAtual;

    // Referência à barra de vida (Slider)
    public Slider barraDeVida;

    void Start()
    {
        // Ao iniciar o jogo, a vida atual é igual à vida máxima
        vidaAtual = vidaMaxima;

        // Configura os valores da barra de vida
        barraDeVida.maxValue = vidaMaxima;
        barraDeVida.value = vidaAtual;
    }

    // Método para receber dano
    public void ReceberDano(int dano)
    {
        // Reduz a vida atual
        vidaAtual -= dano;

        // Garante que a vida fique entre 0 e a vida máxima
        vidaAtual = Mathf.Clamp(vidaAtual, 0, vidaMaxima);

        // Atualiza visualmente a barra de vida
        barraDeVida.value = vidaAtual;
    }
}