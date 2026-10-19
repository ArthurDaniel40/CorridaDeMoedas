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
            return;

        if (jogador == null)
        {
            Debug.LogError("Controlador do jogador não encontrado.", this);
            return;
        }

        jogador.AumentarVelocidade();
        Destroy(other.gameObject);
    }
}