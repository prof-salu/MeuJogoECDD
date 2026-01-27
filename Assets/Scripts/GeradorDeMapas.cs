using UnityEngine;
using UnityEngine.Tilemaps;

public class GeradorDeMapas : MonoBehaviour
{
    [Header("Referencias para o cenario")]
    //Onde vamos desenhar o cenario
    public Tilemap tilemapChao;
    public Tilemap tilemapObstaculos;
    //O tile que será usado para desenhar o cenario
    public Tile tileChao;
    public Tile tileObstaculo;

    public GameObject personagem;

    [Header("Configuracoes do cenario")]
    public int largura = 50;
    public int altura = 50;

    [Range(0, 70)]//Cria um slider que varia entre 0 e 70
    public int porcentagemObstaculos = 20;//20% de chance de ser um obstaculo

    private void Start()
    {
        GerarMapa();

        PosicionarPersonagem();
    }

    private void GerarMapa()
    {
        //Garantir que todos os tiles sejam removidos
        tilemapChao.ClearAllTiles();
        tilemapObstaculos.ClearAllTiles();

        //For aninhado
        for(int x = 0; x < largura; x++)
        {            
            for (int y = 0; y < altura; y++) 
            {
                //Debug.Log("[X: " + x + "], [Y: " + y + "]");
                Vector3Int posicaoAtual = new Vector3Int(x, y, 0);
                //Desenha o cao na camada de chao
                tilemapChao.SetTile(posicaoAtual, tileChao);

                //Verificar se é uma borda (limite do cenario)
                if (x == 0 || y == 0 || x == largura - 1 || y == altura - 1)
                {
                    tilemapObstaculos.SetTile(posicaoAtual, tileObstaculo);
                }
                else
                {
                    //Se não for uma borda, sorteamos a chance de ser um obstaculo

                    //Sorteia um valor inteiro entre 0-99. O valor MAXIMO não entra no sorteio
                    int chance = Random.Range(0, 100);
                    if(chance < porcentagemObstaculos)
                    {
                        tilemapObstaculos.SetTile(posicaoAtual, tileObstaculo);
                    }
                }
            }
        }
    }

    void PosicionarPersonagem()
    {
        Vector3Int posicaoTile;

        while (true)//Gera um laco de repeticao INFINITO
        {
            int x = Random.Range(1, largura - 2);
            int y = Random.Range(1, altura - 2);

            posicaoTile = new Vector3Int(x, y, 0);

            //Verifica se NAO HA um obstaculo na posicao
            if (tilemapObstaculos.GetTile(posicaoTile) == null)
            {
                //Encerra a execução do loop
                break;
            }           
        }
        //Posicionar o personagem bem no centro do tile
        Vector3 novaPosicao = tilemapObstaculos.GetCellCenterWorld(posicaoTile);
        
        personagem.transform.position = novaPosicao;
    }
}
