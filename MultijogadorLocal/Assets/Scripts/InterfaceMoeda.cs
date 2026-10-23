using UnityEngine;
using TMPro;

public class InterfaceMoedas : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textoDeMoedas;
    [SerializeField] private int idJogador = 1;

    private void OnEnable()
    {
        PlayerobserverManage.MoedasAtualizadas += AtualizarTexto;
    }

    private void OnDisable()
    {
        PlayerobserverManage.MoedasAtualizadas -= AtualizarTexto;
    }

    private void Start()
    {
        // Mostra a quantidade atual ao iniciar.
        AtualizarTexto(idJogador, PlayerobserverManage.ObterMoedas(idJogador)
        );
    }

    private void AtualizarTexto(int idAtualizado, int quantidade)
    {
        // Ignora moedas dos outros jogadores.
        if (idAtualizado != idJogador)
            return;

        if (textoDeMoedas != null)
        {
            textoDeMoedas.text = "Moedas: " + quantidade;
        }
        
    }
}