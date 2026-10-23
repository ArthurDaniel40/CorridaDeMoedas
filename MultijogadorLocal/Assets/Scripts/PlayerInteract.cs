using UnityEngine;
using StarterAssets;

public class PlayerInteract : MonoBehaviour
{
    private ThirdPersonController jogador;

    private void Awake()
    {
        jogador = GetComponentInParent<ThirdPersonController>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Moeda"))
        {
            return;
        }

        if (jogador == null)
        {
            Debug.LogError("ThirdPersonController não encontrado no jogador.", this);
            return;
        }

        Debug.Log($"Coleta detectada pelo robô com ID {jogador.PlayerId}");
        PlayerobserverManage.RegistrarMoeda(jogador.PlayerId);
        Destroy(other.gameObject);
    }
}