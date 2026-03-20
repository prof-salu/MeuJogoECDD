using UnityEngine;

using UnityEngine;

public class Loja : MonoBehaviour
{
    public int precoPocao = 50;
    public int quantidadeCura = 50;

    public void ComprarPocaoCura()
    {
        // Busca o jogador ativo na cena
        ControladorPersonagem jogador = FindFirstObjectByType<ControladorPersonagem>();

        if (jogador != null)
        {
            // Validação matemática: O jogador tem dinheiro suficiente?
            if (jogador.ouroAtual >= precoPocao)
            {
                // Deduz o valor
                jogador.ouroAtual -= precoPocao;

                // Aplica o benefício (Cura)
                AtributosUnidadeEmTempoReal atributos = jogador.GetComponent<AtributosUnidadeEmTempoReal>();
                if(atributos != null)
                {
                    atributos.Curar(quantidadeCura);
                }

                Debug.Log("Compra efetuada! Ouro restante: " + jogador.ouroAtual);
            }
            else
            {
                Debug.LogWarning("Ouro insuficiente! Você tem " + jogador.ouroAtual + " e precisa de " + precoPocao);
            }
        }
    }
}