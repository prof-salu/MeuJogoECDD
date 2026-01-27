using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SistemaBatalha : MonoBehaviour
{
    public static SistemaBatalha Instancia;
    
    [Header("Configuração da arena")]
    public GameObject painelUI;
    public GameObject cameraArena;
    public Transform posicaoArena;
    public Transform posicaoPlayer;
    public Transform posicaoInimigo;

    [Header("Prefabs")]
    public GameObject playerPrefab;
    public GameObject inimigoPrefab;
    public GameObject flechaPrefab;

    [Header("Interface")]
    public Button btnSoco;
    public Button btnArco;
    public Button btnCura;
    public TextMeshProUGUI textoInfo;

    //Dados internos
    private GameObject originalPlayer;
    private GameObject clonePlayer;

    private GameObject originalInimigo;
    private GameObject cloneInimigo;

    private AtributosUnidade atrPlayer;
    private AtributosUnidade atrInimigo;

    private Vector3 posicaoCameraOriginal;
    private bool turnoPlayer;

    private void Awake()
    {
        //Singleton --> Garante apenas uma unica instancia de SistemaBatalha na cena.

        { Instancia = this; }
    }

    private void Start()
    {
        if (painelUI)
        {
            painelUI.SetActive(false);
        }
    }

    public void IniciarCombate(GameObject inimigo, GameObject prefabInimigo)
    {        
        //Captura os dados do player e inimgo
        originalInimigo = inimigo;
        inimigo.GetComponent<InimigoTurnos>().DesligaVisaoInimigo();
        originalPlayer = GameObject.FindGameObjectWithTag("Player");

        //Congela o jogador no mundo (desliga o movimento [WASD])
        if (originalPlayer.GetComponent<ControlaPersonagemTurnos>())
        {
            originalPlayer.GetComponent<ControlaPersonagemTurnos>().enabled = false;
        }

        //Move a camera para arena        
        painelUI.SetActive(true);

        if (cameraArena)
        {
            cameraArena.SetActive(true);
            posicaoCameraOriginal = cameraArena.transform.position;
            cameraArena.transform.position = new Vector3(posicaoArena.position.x,
                                               posicaoArena.position.y,
                                               -10);
        }

        //Posiciona os clones na arena
        clonePlayer = Instantiate(playerPrefab, posicaoPlayer.position, Quaternion.identity);
        cloneInimigo = Instantiate(inimigoPrefab, posicaoInimigo.position, Quaternion.identity);

        //Força o perosnagem a aolhar para o inimigo
        AtualizaAnimacao(clonePlayer, 0, 1, 0);

        //Configurar os atributos do player e do inimigo
        atrPlayer = clonePlayer.GetComponent<AtributosUnidade>();
        atrInimigo = cloneInimigo.GetComponent<AtributosUnidade>();

        //Copia os dados atuais do player para o clone
        AtributosUnidade dadosOriginais = originalPlayer.GetComponent<AtributosUnidade>();
        atrPlayer.vidaAtual = dadosOriginais.vidaAtual;
        atrPlayer.vidaMaxima = dadosOriginais.vidaMaxima;
        atrPlayer.nivel = dadosOriginais.nivel;
        atrPlayer.danoSoco = dadosOriginais.danoSoco;
        atrPlayer.danoArco = dadosOriginais.danoArco;

        //Desativar o controle de movimento do clone dentro da arena
        clonePlayer.GetComponent<ControlaPersonagemTurnos>().enabled = false;

        textoInfo.text = "Combate iniciado!";
        turnoPlayer = true;
        AtualizaBotoes();
    }

    void AtualizaBotoes()
    {
        //Habilita/desabilita os botões
        btnSoco.interactable = turnoPlayer;
        btnArco.interactable = turnoPlayer;
        btnCura.interactable = turnoPlayer;
    }

    public void AcaoSoco()
    {//Um IF com um unico comando, pode ser escrito em uma linha apenas
        if (turnoPlayer) StartCoroutine(ExecutarAcao(0));
    }

    public void AcaoArco()
    {//Um IF com um unico comando, pode ser escrito em uma linha apenas
            if (turnoPlayer) StartCoroutine(ExecutarAcao(1));
    }

    public void AcaoCura()
    {//Um IF com um unico comando, pode ser escrito em uma linha apenas
        if (turnoPlayer) StartCoroutine(ExecutarAcao(2));
    }

    IEnumerator ExecutarAcao(int tipo)
    {
        turnoPlayer = false;
        AtualizaBotoes();

        if (tipo == 0)//Soco
        {
            Vector3 startPos = clonePlayer.transform.position;
            Vector3 targetPos = cloneInimigo.transform.position;
            Vector3 direcao = (targetPos - startPos).normalized;
            //Distancia do ataque
            Vector3 pontoAtaque = targetPos - (direcao * 1.5f);

            //Corre
            AtualizaAnimacao(clonePlayer, 1, direcao.x, direcao.y);
            while (Vector3.Distance(clonePlayer.transform.position, pontoAtaque) > 0.1f)
            {
                clonePlayer.transform.position = Vector3.MoveTowards(clonePlayer.transform.position,
                                                                     pontoAtaque,
                                                                     10f * Time.deltaTime);
                yield return null;
            }
            AtualizaAnimacao(clonePlayer, 0, direcao.x, direcao.y);
            //Bate
            //Toca animação do soco
            clonePlayer.GetComponentInChildren<Animator>().SetTrigger("AtaqueSoco");
            textoInfo.text = "Acertou um soco!";
            yield return new WaitForSeconds(0.3f);
            atrInimigo.ReceberDano(atrPlayer.danoSoco);
            yield return new WaitForSeconds(0.5f);

            //Volta
            Flip(clonePlayer);
            AtualizaAnimacao(clonePlayer, 1, direcao.x, direcao.y);
            while (Vector3.Distance(clonePlayer.transform.position, startPos) > 0.1f)
            {
                clonePlayer.transform.position = Vector3.MoveTowards(clonePlayer.transform.position,
                                                                     startPos,
                                                                     10f * Time.deltaTime);
                yield return null;
            }

            clonePlayer.transform.position = startPos;
            Flip(clonePlayer);
            AtualizaAnimacao(clonePlayer, 0, 1, 0);
        }
        else if (tipo == 1) //Arco
        {
            AtualizaAnimacao(clonePlayer, 0, 1, 0);
            clonePlayer.GetComponentInChildren<Animator>().SetTrigger("AtaqueArco");
            textoInfo.text = "Acertou uma flechada!";
            yield return new WaitForSeconds(0.5f);
            Instantiate(flechaPrefab, clonePlayer.transform.position, Quaternion.identity);
            atrInimigo.ReceberDano(atrPlayer.danoArco);
        }
        else if (tipo == 2) //Cura
        {//Cura em 20% da vida
            atrPlayer.ReceberCura((int) (atrPlayer.vidaMaxima * 0.2f));
            textoInfo.text = "Recuperou vida!";
        }
        yield return new WaitForSeconds(1f);

        if(atrInimigo.vidaAtual <= 0)
        {
            //Vitoria jogador
            StartCoroutine(EncerrarBatalha(true));
        }
        else
        {
            //Vez do inimigo
            StartCoroutine(TurnoInimigo());
        }
    }

    IEnumerator TurnoInimigo()
    {
        textoInfo.text = "Inimigo atacando!";
        yield return new WaitForSeconds(1f);

        if (cloneInimigo)
        {
            Vector3 startPos = cloneInimigo.transform.position;
            Vector3 targetPos = clonePlayer.transform.position;
            Vector3 direcao = (targetPos - startPos).normalized;
            Vector3 pontoAtaque = targetPos - (direcao * 1.5f);

            //Corre
            while(Vector3.Distance(cloneInimigo.transform.position, pontoAtaque) > 0.1f)
            {
                cloneInimigo.transform.position = Vector3.MoveTowards(cloneInimigo.transform.position,
                                                                      pontoAtaque,
                                                                      8f * Time.deltaTime);
                yield return null;
            }

            //Bate
            atrPlayer.ReceberDano(atrInimigo.danoSoco);
            textoInfo.text = "Levou um soco!";
            yield return new WaitForSeconds(0.5f);

            //Volta
            while(Vector3.Distance(cloneInimigo.transform.position, startPos) > 0.1f)
            {
                cloneInimigo.transform.position = Vector3.MoveTowards(cloneInimigo.transform.position,
                                                                     startPos,
                                                                     8f * Time.deltaTime);
                yield return null;
            }
        }

        if(atrPlayer.vidaAtual <= 0)
        {
            //Player perdeu
            StartCoroutine(EncerrarBatalha(false));
        }
        else
        {
            //Ataque do player
            textoInfo.text = "Sua vez ...";
            turnoPlayer = true;
            AtualizaBotoes();
        }
    }

    IEnumerator EncerrarBatalha(bool vitoria)
    {
        if (vitoria)
        {
            textoInfo.text = "VITÓRIA!!!";

            //XP
            AtributosUnidade statsOriginais = originalPlayer.GetComponent<AtributosUnidade>();
            statsOriginais.GanharXp(atrInimigo.valorXp);
            statsOriginais.vidaAtual = atrPlayer.vidaAtual;

            yield return new WaitForSeconds(2f);

            statsOriginais.AtualizaInterface();//Atualiza a interface quando voltar ao mundo aberto.

            Destroy(originalInimigo);//Remove o inimigo da cena
        }
        else
        {
            textoInfo.text = "DERROTA...";
            yield return new WaitForSeconds(2f);
            //Importar o SceneManager. Recarrega a cena em caso de derrota
            //SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            GameManager.instancia.GameOVer();
        }

        //Limpeza e restauração da Arena
        Destroy(cloneInimigo);
        Destroy(clonePlayer);
        painelUI.SetActive(false);
        cameraArena.SetActive(false);
        originalPlayer.GetComponent<ControlaPersonagemTurnos>().enabled = true;
    }

    void AtualizaAnimacao(GameObject personagem, float velocidade, float x, float y)
    {
        if (personagem)
        {
            Animator anim = personagem.GetComponentInChildren<Animator>();
            anim.SetFloat("Velocidade", velocidade);
            anim.SetFloat("Horizontal", x);
            anim.SetFloat("Vertical", y);
        }
    }

    void Flip(GameObject personagem)
    {
        if (personagem)
        {
            Vector3 escala = personagem.transform.localScale;
            personagem.transform.localScale = new Vector3(-escala.x, escala.y, escala.z);
        }
    }
}
