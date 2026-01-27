using UnityEngine;
using System.Collections;

public class ControlaPersonagemTurnos : MonoBehaviour
{
    //Variaveis de movimento
    public float velocidadeMovimento = 5f;
    private Rigidbody2D rb;
    private Vector2 direcaoMovimento;

    //Controle de direção
    private bool olhandoPraDireita = true;

    //Componentes
    private Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        //Pega os inputs do teclado [setas ou WASD]
        direcaoMovimento.x = Input.GetAxisRaw("Horizontal");
        direcaoMovimento.y = Input.GetAxisRaw("Vertical");

        //magnitude --> retorna o "tamanho" do vetor.
        animator.SetFloat("Velocidade", direcaoMovimento.magnitude);

        //Apenas atualiza a anmimação quando o personagem se mover.
        if (direcaoMovimento.magnitude > 0.01f)
        {
            //Enviar os valores para o animator
            animator.SetFloat("Horizontal", direcaoMovimento.x);
            animator.SetFloat("Vertical", direcaoMovimento.y);
        }

        Virar();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = direcaoMovimento.normalized * velocidadeMovimento;
    }

    private void Virar()
    {
        if (direcaoMovimento.x < 0 && olhandoPraDireita == true
            || direcaoMovimento.x > 0 && olhandoPraDireita == false)
        {
            //Caso a condição seja VERDADEIRA, inverte o valor
            olhandoPraDireita = !olhandoPraDireita;

            //Captura escala atual do personagem e multiplica -1, invertendo a direção
            Vector3 escala = transform.localScale;
            escala.x *= -1;
            transform.localScale = escala;
        }
    }
}
