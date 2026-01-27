using UnityEngine;

public class Porta : MonoBehaviour
{
    public void DestrancarPorta()
    {
        Debug.Log("PORTA DESTRANCADA! --> " + gameObject.name);

        //Desliga o tilemap da porta
        gameObject.SetActive(false);
    }
}
