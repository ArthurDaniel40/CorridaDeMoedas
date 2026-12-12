using UnityEngine;
using StarterAssets;

public class ClasseGerenciadora : MonoBehaviour
{
    private ThirdPersonController jogador;

    private void Awake()
    {
        jogador = GetComponentInParent<ThirdPersonController>();
    }

    private void OnTriggerEnter(Collider outroObjeto)
    {
        if (!outroObjeto.CompareTag("Moeda"))
            return;

        if (jogador == null)
        {
            Debug.LogError(
                "ThirdPersonController não encontrado!", this);
            return;
        }

        if (!outroObjeto.enabled) return;
        outroObjeto.enabled = false;
        PlayerobserverManage.RegistrarMoeda(jogador.PlayerId);
        Destroy(outroObjeto.gameObject);
    }
}
