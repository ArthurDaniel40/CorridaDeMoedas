using UnityEngine;
using StarterAssets;

public class ClasseGerenciadora : MonoBehaviour
{
    private ThirdPersonController jogador;

    private void Awake()
    {
        jogador =
            GetComponentInParent<ThirdPersonController>();
    }

    private void OnTriggerEnter(Collider outroObjeto)
    {
        if (!outroObjeto.CompareTag("Moeda"))
            return;

        if (jogador == null)
        {
            Debug.LogError(
                "ThirdPersonController nao encontrado!",
                this
            );
            return;
        }

        Debug.Log(
            "Moeda coletada pelo jogador: " +
            jogador.PlayerId
        );

        // O evento ja aumenta a velocidade.
        PlayerobserverManage.RegistrarMoeda(
            jogador.PlayerId
        );

        // Impede que a moeda seja coletada
        // novamente no mesmo frame.
        outroObjeto.gameObject.SetActive(false);

        Destroy(outroObjeto.gameObject);
    }
}