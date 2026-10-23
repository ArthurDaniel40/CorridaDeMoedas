using UnityEngine;
using System;
using System.Collections.Generic;

public class PlayerobserverManage : MonoBehaviour
{
    // Envia o ID do jogador e a quantidade atual de moedas.
    public static event Action<int, int> MoedasAtualizadas;

    // Mantém o evento usado pelo sistema de velocidade.
    public static event Action<int> MoedaColetada;

    private static readonly Dictionary<int, int> moedasPorJogador =
        new Dictionary<int, int>();

    public static void RegistrarMoeda(int idJogador)
    {
        if (idJogador <= 0)
        {
            Debug.LogWarning($"ID inválido ao registrar moeda: {idJogador}");
            return;
        }

        if (!moedasPorJogador.ContainsKey(idJogador))
        {
            moedasPorJogador[idJogador] = 0;
        }

        moedasPorJogador[idJogador]++;
        int totalMoedas = moedasPorJogador[idJogador];

        Debug.Log($"Jogador {idJogador} coletou uma moeda. Total: {totalMoedas}");

        MoedasAtualizadas?.Invoke(idJogador, totalMoedas);
        MoedaColetada?.Invoke(idJogador);
    }

    public static int ObterMoedas(int idJogador)
    {
        return moedasPorJogador.TryGetValue(idJogador, out int moedas)
            ? moedas
            : 0;
    }

    public static void ResetarMoedas()
    {
        moedasPorJogador.Clear();
        MoedasAtualizadas?.Invoke(1, 0);
        MoedasAtualizadas?.Invoke(2, 0);
    }
}


