using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AtributosUnidade : MonoBehaviour
{
    //Comentario
    public string nome;    //Alfanumerico
    public int vidaMaxima; //Inteiro
    public int vidaAtual;  //Inteiro
    public int danoSoco;       //Inteiro
    public int danoArco;       //Inteiro

    private SpriteRenderer render;
    private Color corOrignal;

    //Leveling
    [Header("Atributos de progressão")]
    public int nivel = 1;
    public int xpAtual = 0;
    public int xpParaProximoNivel = 100;
    public int valorXp = 50;

    public Slider barraDeVida;
    public TextMeshProUGUI textoNivel;

    private void Start()
    {
        vidaAtual = vidaMaxima;
        render = GetComponent<SpriteRenderer>(); //capturao componente SpriteRender
        corOrignal = render.color;//Captura a cor orignal
        AtualizaInterface();
    }

    //Função para aplicar dano a unidade
    public void ReceberDano(int danoRecebido)
    {
        //vidaAtual = vidaAtual - danoRecebido;
        vidaAtual -= danoRecebido;
        AtualizaInterface();
        if (vidaAtual <= 0) 
        {
            vidaAtual = 0;
            Morrer();
        }
        //Inicializa a corotina EfeitoDano
        StartCoroutine(EfeitoVisual(Color.red));
    }

    public void ReceberCura(int quantidade)
    {
        //Personagem morreu, ignora
        if (vidaAtual <= 0)
        {
            return;
        }

        vidaAtual += quantidade;
        AtualizaInterface();

        if (vidaAtual > vidaMaxima)
        {
            vidaAtual = vidaMaxima;
        }

        StartCoroutine(EfeitoVisual(Color.green));
    }

    public void Morrer()
    {
        //Altera a cor para cinza
        render.color = Color.gray;
    }

    IEnumerator EfeitoVisual(Color color)
    {
        if(vidaAtual > 0)
        {
            render.color = color;
            yield return new WaitForSeconds(0.15f);
            render.color = corOrignal;
        }
    }

    public void GanharXp(int quantidade)
    {
        if (vidaAtual > 0)
        {
            //xpAtual = xpAtual + quantidade;
            xpAtual += quantidade;
            Debug.Log(nome + " ganhou " + quantidade + " de XP.");
        }

        while (xpAtual >= xpParaProximoNivel)
        {
            SubirDeNivel();
        }

        AtualizaInterface();
    }

    private void SubirDeNivel()
    {
        xpAtual -= xpParaProximoNivel;

        //Personagem subiu de nivel
        nivel++;
        vidaMaxima += 10;
        danoSoco += 2;
        danoArco += 4;

        //Recupera a HP
        vidaAtual = vidaMaxima;

        //Type Casting -> convertendo de float para int
        xpParaProximoNivel = (int)(xpParaProximoNivel * 1.3f);
        AtualizaInterface();
        Debug.LogWarning(nome + " SUBIU DE NIVEL " + nivel + "!");
    }

    public void AtualizaInterface()
    {
        if(barraDeVida != null)
        {
            barraDeVida.maxValue = vidaMaxima;
            barraDeVida.value = vidaAtual;
        }        

        if(textoNivel != null)
        {
            textoNivel.text = "Nível " + nivel + " | XP: " + xpAtual + "/" + xpParaProximoNivel;
        }        
    }
}