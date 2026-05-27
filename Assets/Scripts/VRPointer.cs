using UnityEngine;

public class VRPointer : MonoBehaviour
{
    [Header("Configurações do Apontador")]
    [Tooltip("Distância máxima que o laser alcança")]
    public float distanciaMaxima = 10f;

    void Update()
    {
        // Detecta se o usuário apertou o gatilho direito (Quest) OU o botão esquerdo do mouse (Simulador)
        bool clicou = OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger, OVRInput.Controller.RTouch) || Input.GetMouseButtonDown(0);

        if (clicou)
        {
            RaycastHit hit;
            
            // Dispara um raio físico da posição deste objeto, apontando para frente
            if (Physics.Raycast(transform.position, transform.forward, out hit, distanciaMaxima))
            {
                // Verifica se o objeto que o raio bateu possui o script do Trello
                TrelloBoard quadroTrello = hit.collider.GetComponent<TrelloBoard>();
                
                // Se encontrou o script, executa a função de abrir
                if (quadroTrello != null)
                {
                    quadroTrello.AbrirNavegador();
                }
            }
        }
    }
}