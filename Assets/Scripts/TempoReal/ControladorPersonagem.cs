using System.Collections;
using UnityEditor.Build;
using UnityEngine;

public class ControladorPersonagem : MonoBehaviour
{
    [Header("Economia e Progressão")]
    public int ouroAtual = 0;
    public int xpAtual = 0;
    public int nivelAtual = 1;
    public int xpParaProximoNivel = 100; // Limite inicial

    //Variaveis de movimento
    public float velocidadeMovimento = 5f;
    private Rigidbody2D rb;
    private Vector2 direcaoMovimento;

    //Controle de dire��o
    private bool olhandoPraDireita = true;

    //Componentes
    private Animator animator;

    //Atributos do personagem
    private AtributosUnidadeEmTempoReal meusAtributos;

    //Variaveis de ataque
    public Transform pontoDeAtaque;
    public Transform pontoDeAtaqueCima;
    public Transform pontoDeAtaqueBaixo;
    public float alcanceAtaque = 0.5f;
    public LayerMask camadaInimigo;
    public float tempoRecargaAtaque = 1f; //1 segundo de recarga
    private float tempoUltimoAtaque = 0f; //Quando o jogador realizou o ultimo ataque

    private bool estaAtacando = false;
    public GameObject prefabFlecha;
    public float delayFlecha = 0.3f;

    [Header("Habilidade de cura")]
    public int nivelMinimoCura = 3;
    public float tempoRecargaCura = 30f;
    private float tempoUltimaCura = -30f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        meusAtributos = GetComponent<AtributosUnidadeEmTempoReal>();
    }

    // Update is called once per frame
    void Update()
    {
        if (estaAtacando)
        {
            rb.linearVelocity = Vector2.zero;
            animator.SetFloat("Velocidade", 0);
            return;//Ignora o resto do UPDATE neste frame
        }


        //TODA CAPTURA DE DADOS DEVE SER FEITA DENTRO DO UPDATE 

        //Pega os inputs do teclado [setas ou WASD]
        direcaoMovimento.x = Input.GetAxisRaw("Horizontal");
        direcaoMovimento.y = Input.GetAxisRaw("Vertical");

        //magnitude --> retorna o "tamanho" do vetor.
        animator.SetFloat("Velocidade", direcaoMovimento.magnitude);

        //Apenas atualiza a anmima��o quando o personagem se mover.
        if (direcaoMovimento.magnitude > 0.01f)
        {
            //Enviar os valores para o animator
            animator.SetFloat("Horizontal", direcaoMovimento.x);
            animator.SetFloat("Vertical", direcaoMovimento.y);
        }

        Virar();

        if (Input.GetMouseButtonDown(0) && Time.time >= tempoRecargaAtaque + tempoUltimoAtaque)
        {
            //Atacar();
            StartCoroutine(AtaqueArco());
            tempoUltimoAtaque = Time.time;
        }

        if (Input.GetMouseButtonDown(1) && meusAtributos.nivel >= nivelMinimoCura &&
            Time.time >= tempoRecargaCura + tempoUltimaCura)
        {
            UsarCura();
            tempoUltimaCura = Time.time;
        }
    }

    private void FixedUpdate()
    {
        //Apenas calcula a nova posi��o se o personagem n�o esta atacando
        if (estaAtacando == false)
        {
            rb.linearVelocity = direcaoMovimento.normalized * velocidadeMovimento;
        }
    }

    private void Virar()
    {
        if (direcaoMovimento.x < 0 && olhandoPraDireita == true
            || direcaoMovimento.x > 0 && olhandoPraDireita == false)
        {
            //Caso a condi��o seja VERDADEIRA, inverte o valor
            olhandoPraDireita = !olhandoPraDireita;

            //Captura escala atual do personagem e multiplica -1, invertendo a dire��o
            Vector3 escala = transform.localScale;
            escala.x *= -1;
            transform.localScale = escala;
        }
    }

    private void Atacar()
    {
        //Debug.Log("Atacando");

        //Detectar os inimigos
        Collider2D[] inimigosAtingidos = Physics2D.OverlapCircleAll(pontoDeAtaque.position,
                                                                    alcanceAtaque,
                                                                    camadaInimigo);
        //Aplicar o Dano
        foreach (Collider2D inimigo in inimigosAtingidos)
        {
            AtributosUnidadeEmTempoReal atributosInimigos =
                                            inimigo.GetComponent<AtributosUnidadeEmTempoReal>();

            if (atributosInimigos.vidaAtual > 0)
            {
                atributosInimigos.ReceberDano(meusAtributos.dano);
            }
        }

    }

    IEnumerator AtaqueArco()
    {
        estaAtacando = true;
        rb.linearVelocity = Vector2.zero;
        animator.SetTrigger("AtaqueArco");

        float x = animator.GetFloat("Horizontal");
        float y = animator.GetFloat("Vertical");

        //Definindo a posi��o inicial (quando inicia a cena)
        //Mathf.Abs(x) --> valor absoluto [sem sinal]
        if (Mathf.Abs(x) < 0.01f && Mathf.Abs(y) < 0.01f)
        {
            x = 0f;
            y = -1f;
        }

        Transform pontoSelecionado = pontoDeAtaque;

        if (y > 0f)
        {
            pontoSelecionado = pontoDeAtaqueCima;
        }
        else if (y < 0f)
        {
            pontoSelecionado = pontoDeAtaqueBaixo;
        }

        //Adiciona o atraso para criar a flecha (sincronizar com a anima��o)
        yield return new WaitForSeconds(delayFlecha);

        //Verifica a posi��o atual do personagem
        float angulo = Mathf.Atan2(y, x) * Mathf.Rad2Deg;
        Quaternion rotacaoFlecha = Quaternion.Euler(0, 0, angulo);

        //Cria dinamicamente uma nova flecha na cena.
        Instantiate(prefabFlecha, pontoSelecionado.position, rotacaoFlecha);
        yield return new WaitForSeconds(tempoRecargaAtaque - delayFlecha);
        estaAtacando = false;
    }

    private void UsarCura()
    {
        //Calcula o percentual de cura (Type Casting)
        int quantidadeCura = (int)(meusAtributos.vidaMaxima * 0.2f);

        //Chama a fun��o de cura
        meusAtributos.Curar(quantidadeCura);

        Debug.LogWarning("JOGADOR usou CURA e recuperou " + quantidadeCura + " de HP!");
    }

    private void OnDrawGizmosSelected()
    {
        //Desenha o Gizmo do alcance de ataque no Editor da Unity apenas
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(pontoDeAtaque.position, alcanceAtaque);
    }
    public void GanharRecompensa(int ouro, int xp)
    {
        ouroAtual += ouro;
        xpAtual += xp;
        Debug.Log("Recebeu " + ouro + " de Ouro e " + xp + " de XP! Ouro total: " + ouroAtual);
        VerificarLevelUp();
    }

    // NOVO: Lógica de progressão
    private void VerificarLevelUp()
    {
        // Se o XP acumulado atingiu ou passou o limite
        if (xpAtual >= xpParaProximoNivel)
        {
            xpAtual -= xpParaProximoNivel; // Desconta o XP gasto para subir de nível
            nivelAtual++;

            // CURVA MATEMÁTICA: O próximo nível exige 50% a mais de XP (Multiplica por 1.5)
            xpParaProximoNivel = Mathf.RoundToInt(xpParaProximoNivel * 1.5f);

            // Aumenta os atributos (Acessando o script AtributosUnidadeEmTempoReal)
            if (meusAtributos != null)
            {
                meusAtributos.vidaMaxima += 20; // Bônus de vida
                meusAtributos.dano += 5;        // Bônus de dano
                meusAtributos.Curar(meusAtributos.vidaMaxima); // Recupera toda a vida ao upar
            }

            Debug.LogWarning("LEVEL UP! Nível: " + nivelAtual + ". Próximo nível requer: " + xpParaProximoNivel + " XP.");
            
            // Verifica novamente caso o jogador tenha ganho muito XP e suba 2 níveis de uma vez
            VerificarLevelUp(); 
        }
    }
}

