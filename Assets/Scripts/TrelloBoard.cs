using UnityEngine;

public class TrelloBoard : MonoBehaviour
{
    [Header("Configurações do Link")]
    [Tooltip("Cole aqui o link do seu quadro do Trello")]
    public string urlTrello = "https://trello.com/";

    // Função pública que será acionada pelo controle VR
    public void AbrirNavegador()
    {
        Application.OpenURL(urlTrello);
        Debug.Log("Comando de abrir navegador enviado!");
    }
}