
using UnityEngine;
using System;
using System.Collections.Generic;

public class PlayerobserverManage : MonoBehaviour
{
    public static event Action<int> MoedasAtualizadas;
    public static event Action<int> MoedaColetada;

    private static readonly Dictionary<int, int> moedasPorJogador =
        new Dictionary<int, int>();

    public static void RegistrarMoeda(int idJogador)
    {
        if (!moedasPorJogador.ContainsKey(idJogador))
            moedasPorJogador[idJogador] = 0;

        moedasPorJogador[idJogador]++;

        MoedasAtualizadas?.Invoke(moedasPorJogador[idJogador]);
        MoedaColetada?.Invoke(idJogador);
    }

    public static int ObterMoedas(int idJogador)
    {
        return moedasPorJogador.TryGetValue(idJogador, out int moedas)
            ? moedas
            : 0;
    }
}
