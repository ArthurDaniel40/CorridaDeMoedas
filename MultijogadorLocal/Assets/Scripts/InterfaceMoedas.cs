using UnityEngine;
using System;
using TMPro;

public class InterfaceMoedas : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textoDeMoedas;
    private void OnEnable()
    {
        PlayerobserverManage.MoedasAtualizadas += AtualizarTexto;
    }

    private void OnDisable()
    {
        PlayerobserverManage.MoedasAtualizadas -= AtualizarTexto;
    }

    private void AtualizarTexto(int minhasMoedas)
    {
        if (textoDeMoedas != null)
        {
            textoDeMoedas.text = "Moedas: " + minhasMoedas.ToString();
        }
        Debug.Log("pegou uma moeda" + minhasMoedas);
    }
}
