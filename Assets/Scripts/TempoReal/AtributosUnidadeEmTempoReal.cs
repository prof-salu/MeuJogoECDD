using UnityEngine;
using System.Collections;

public class AtributosUnidadeEmTempoReal : MonoBehaviour
{
    //Comentario
    [Header("Atributos de personagem")]
    public string nome;    //Alfanumerico
    public int vidaMaxima; //Inteiro
    public int vidaAtual;  //Inteiro
    public int dano;       //Inteiro

    //Leveling
    [Header("Atributos de progressão")]
    public int nivel = 1;
    public int xpAtual = 0;
    public int xpParaProximoNivel = 100;
    public int valorXp = 50;

    private SpriteRenderer render;
    private Color corOrignal;

    private void Start()
    {
        vidaAtual = vidaMaxima;
        render = GetComponent<SpriteRenderer>(); //captura o componente SpriteRender
        corOrignal = render.color;//Captura a cor orignal
    }

    //Função para aplicar dano a unidade
    public void ReceberDano(int danoRecebido)
    {
        //vidaAtual = vidaAtual - danoRecebido;
        vidaAtual -= danoRecebido;

        if (vidaAtual <= 0)
        {
            vidaAtual = 0;
            Morrer();
        }
        //Inicializa a corotina EfeitoDano
        StartCoroutine(EfeitoDano());
    }

    public void Morrer()
    {
        //Altera a cor para cinza
        render.color = Color.gray;

        //Desliga o colisor do inimigo derrotado
        GetComponent<BoxCollider2D>().enabled = false;

        //Encontra o jogador na cena
        ControladorPersonagem jogador = FindFirstObjectByType<ControladorPersonagem>();
        ControladorInimigo inimigo = GetComponent<ControladorInimigo>();

        //Acessa o script de atributos e concede a XP
        jogador.GetComponent<AtributosUnidadeEmTempoReal>().GanharXp(valorXp);

        if(inimigo != null)
        {
            //Desliga o controle do inimigo
            inimigo.enabled = false;
        }

        if(jogador != null && jogador.GetComponent<AtributosUnidadeEmTempoReal>().vidaAtual <= 0)
        {
            //Desliga o controle do jogador
            jogador.enabled = false;
        }
    }

    IEnumerator EfeitoDano()
    {
        if (vidaAtual > 0)
        {
            render.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            render.color = corOrignal;
        }
    }

    public void Curar(int quantidade)
    {
        //Personagem morreu, ignora
        if (vidaAtual <= 0)
        {
            return;
        }

        vidaAtual += quantidade;

        if (vidaAtual > vidaMaxima)
        {
            vidaAtual = vidaMaxima;
        }

        StartCoroutine (EfeitoCura());
    }

    IEnumerator EfeitoCura()
    {
        render.color = Color.green;

        yield return new WaitForSeconds(0.2f);

        if(vidaAtual > 0)
        {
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

        while(xpAtual >= xpParaProximoNivel)
        {
            SubirDeNivel();
        }
    }

    private void SubirDeNivel()
    {
        xpAtual -= xpParaProximoNivel;

        //Personagem subiu de nivel
        nivel++;
        vidaMaxima += 10;
        dano += 2;

        //Recupera a HP
        vidaAtual = vidaMaxima;

        //Type Casting -> convertendo de float para int
        xpParaProximoNivel = (int) (xpParaProximoNivel * 1.3f);

        Debug.LogWarning(nome + " SUBIU DE NIVEL " + nivel + "!");
    }
}
