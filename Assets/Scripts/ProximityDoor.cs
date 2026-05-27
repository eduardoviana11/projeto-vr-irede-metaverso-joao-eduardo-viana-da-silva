using UnityEngine;

public class ProximityDoor : MonoBehaviour
{
    [Header("Componentes")]
    [Tooltip("Arraste aqui o objeto da porta que vai girar")]
    public Transform portaMesh; 

    [Header("Configurações de Movimento")]
    [Tooltip("Ângulo de abertura da porta (ex: 90 ou -90 dependendo do lado que abre)")]
    public float anguloAbertura = 90f;
    [Tooltip("Velocidade da animação de abertura")]
    public float velocidade = 3f;

    private bool jogadorPerto = false;
    private Quaternion rotacaoFechada;
    private Quaternion roracaoAberta;

    void Start()
    {
        // Se você esquecer de arrastar o Mesh no Inspector, o script usa o próprio objeto
        if (portaMesh == null)
        {
            portaMesh = transform;
        }

        // Grava a rotação inicial da porta (fechada)
        rotacaoFechada = portaMesh.localRotation;
        
        // Calcula a rotação de quando ela estiver aberta (somando o ângulo no eixo Y)
        roracaoAberta = Quaternion.Euler(
            portaMesh.localEulerAngles.x, 
            portaMesh.localEulerAngles.y + anguloAbertura, 
            portaMesh.localEulerAngles.z
        );
    }

    void Update()
    {
        // Define para qual rotação a porta deve ir com base na presença do jogador
        Quaternion rotacaoAlvo = jogadorPerto ? roracaoAberta : rotacaoFechada;

        // Faz o giro suave (Slerp) da rotação atual em direção à rotação alvo
        portaMesh.localRotation = Quaternion.Slerp(
            portaMesh.localRotation, 
            rotacaoAlvo, 
            Time.deltaTime * velocidade
        );
    }

    // Quando o jogador entra na área do sensor
    private void OnTriggerEnter(Collider outro)
    {
        if (outro.CompareTag("Player") || outro.CompareTag("Hand"))
        {
            jogadorPerto = true;
        }
    }

    // Quando o jogador sai da área do sensor
    private void OnTriggerExit(Collider outro)
    {
        if (outro.CompareTag("Player") || outro.CompareTag("Hand"))
        {
            jogadorPerto = false;
        }
    }
}