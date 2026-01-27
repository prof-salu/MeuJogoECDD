using System.Collections.Generic;
using UnityEngine;

public class Chave : MonoBehaviour
{
    //Lista de portas que podem ser abertas pela chave
    public List<Porta> portasParaAbrir;

    //TODA COLISÃO PARA SER COMPUTADA AMBOS OS GAMEOBJECTS PRECISAM POSSUIR COLISORES
    //E PELO MENOS UM DELES UM RIGIDBODY.

    //Função da propria Unity que gerencia a colisão de gameobjects com trigger ativo.
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Verifica se o gameobject que colidiu possui a tag Player
        //A verificação é case sensitive, ou seja, ela enxerga diferença entre maiusculas e minusculas
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("PEGOU A " + gameObject.name.ToUpper());

            foreach(Porta porta in portasParaAbrir)
            {
                porta.DestrancarPorta();
            }

            //Apaga a chave
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Colidiu com o personagem [collision]");
    }
}
