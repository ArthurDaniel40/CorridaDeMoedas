using UnityEngine;
using TMPro;

public class InterfaceMoeda : MonoBehaviour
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
        AtualizarTexto(
            idJogador,
            PlayerobserverManage.ObterMoedas(idJogador)
        );
    }

    private void AtualizarTexto(int idAtualizado, int quantidade)
    {
        if (idAtualizado != idJogador)
            return;

        if (textoDeMoedas == null)
        {
            Debug.LogError(
                $"O texto de moedas do jogador {idJogador} não foi atribuído!",
                this
            );
            return;
        }

        textoDeMoedas.text = "Moedas: " + quantidade;

        Debug.Log(
            $"Interface do jogador {idJogador} atualizada: {quantidade}"
        );
    }
}