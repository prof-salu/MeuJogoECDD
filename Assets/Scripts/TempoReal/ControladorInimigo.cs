using System.Collections;
using UnityEngine;

public class ControladorInimigo : MonoBehaviour
{
    [Header("Variaveis de movimento")]
    public float velocidadeMovimento = 2.5f;
    public float alcanceDeteccao = 8f;

    [Header("Atributos de combate")]
    public float alcanceAtaque = 1.5f;
    public float tempoRecargaAtaque = 2f;
    public float tempoPreparacaoAtaque = 0.7f;
    public Color corAtaque = Color.yellow;

    [Header("Recompensas")]
    public int ouroDrop = 15; // Quanto de ouro este inimigo dá
    public int xpDrop = 40;   // Quanto de XP este inimigo dá
    private bool jaMorreu = false; // Trava para não dar recompensa duas vezes

    //Componentes
    private Rigidbody2D rb;
    private Transform alvo;//Posi��o do jogador
    private SpriteRenderer render;
    private Color corOriginal;
    private AtributosUnidadeEmTempoReal meusAtributos;
    private AtributosUnidadeEmTempoReal atributosAlvo;


    //Variaveis de controle
    private bool estaAtacando = false;
    private bool podeAtacar = true;
    //Controla se o inimigo viu o jogador
    private bool jogadorDetectado = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        render = GetComponent<SpriteRenderer>();
        corOriginal = render.color;
        meusAtributos = GetComponent<AtributosUnidadeEmTempoReal>();

        //Procura pelo jogador no come�o da fase
        ControladorPersonagem jogador = FindFirstObjectByType<ControladorPersonagem>();
        if(jogador != null)
        {
            alvo = jogador.transform;
            atributosAlvo = jogador.GetComponent<AtributosUnidadeEmTempoReal>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (meusAtributos != null && meusAtributos.vidaAtual <= 0 && !jaMorreu)
        {
            jaMorreu = true;
            ConcederRecompensa();
            Destroy(gameObject);
            return; 
        }
        //Se o jogador nao esta na cena ou se o inimigo ja estiver atacando
        if (alvo == null || estaAtacando == true)
        {
            //nao faz nada
            return;
        }

        //Calcula a distancia para o jogador
        float distanciaAlvo = Vector2.Distance(transform.position, alvo.position);

        if(jogadorDetectado == false)
        {
            if(distanciaAlvo <= alcanceDeteccao)
            {
                jogadorDetectado = true;
            }
            else
            {
                //Se n�o detectou, n�o faz nada.
                return;
            }
        }

        if (distanciaAlvo <= alcanceAtaque && podeAtacar == true)
        {
            //Inicia o ataque
            StartCoroutine(Atacar());
        }
    }

    IEnumerator Atacar()
    {
        //1. Inicio o estado de ataque
        podeAtacar = false;
        estaAtacando = true;//Trava o movimento no fixedupdate
        rb.linearVelocity = Vector2.zero;//Garante que ele parou

        //2. Sinaliza o ataque
        render.color = corAtaque;
        yield return new WaitForSeconds(tempoPreparacaoAtaque);

        //3. Executa o ataque.
        //O dano s� � aplicado se o jogador estiver no alcance
        float distanciaAlvo = Vector2.Distance(transform.position, alvo.position);
        if (distanciaAlvo <= alcanceAtaque && atributosAlvo.vidaAtual > 0)
        {
            atributosAlvo.ReceberDano(meusAtributos.dano);
        }

        //4. Cooldown
        render.color = corOriginal;
        yield return new WaitForSeconds(tempoRecargaAtaque);

        //5. Reset dos estados
        estaAtacando = false;
        podeAtacar = true;

    }

    private void FixedUpdate()
    {
        //Se esta atacando, nao tem alvo ou nao detectou o jogador, fica parado.
        if(alvo == null || estaAtacando == true  || !jogadorDetectado)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        float distanciaAlvo = Vector2.Distance(transform.position, alvo.position);

        if (distanciaAlvo > alcanceAtaque)
        {
            Vector2 direcao = (alvo.position - transform.position).normalized;
            rb.linearVelocity = direcao * velocidadeMovimento;
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void OnDrawGizmosSelected()
    {
        //Desenha o range do ataque
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, alcanceAtaque);

        //Desenha o range de detec��o
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, alcanceDeteccao);
    }
    private void ConcederRecompensa()
    {
        if (alvo != null)
        {
            ControladorPersonagem jogador = alvo.GetComponent<ControladorPersonagem>();
            if (jogador != null)
            {
                jogador.GanharRecompensa(ouroDrop, xpDrop);
            }
        }
    }
}
