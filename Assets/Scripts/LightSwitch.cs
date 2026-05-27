using UnityEngine;

public class LightSwitch : MonoBehaviour
{
    [Header("Configurações da Luz")]
    [Tooltip("Arraste as luzes que este interruptor vai controlar")]
    public Light[] luzes; 

    [Header("Áudio (Opcional)")]

    private bool luzLigada = true;
    
    // Variável para criar um "Cooldown" e evitar que a luz pisque freneticamente 
    // se a mão do VR tremer dentro do colisor
    private bool podeApertar = true; 

    // Esta função é chamada automaticamente quando algo entra no colisor tipo "Trigger"
    private void OnTriggerEnter(Collider outro)
    {
        // Verifica se quem tocou foi a mão do jogador
        if (podeApertar && (outro.CompareTag("Player") || outro.CompareTag("Hand")))
        {
            AlternarLuzes();
            
            // Bloqueia novos cliques por meio segundo
            podeApertar = false;
            Invoke(nameof(ResetarInterruptor), 0.5f);
        }
    }

    public void AlternarLuzes()
    {
        luzLigada = !luzLigada; // Inverte o estado atual (se era true, vira false e vice-versa)

        // Passa por todas as luzes da lista e liga/desliga
        foreach (Light luz in luzes)
        {
            if (luz != null)
            {
                luz.enabled = luzLigada;
            }
        }
    }

    private void ResetarInterruptor()
    {
        podeApertar = true; // Libera para apertar de novo
    }
}