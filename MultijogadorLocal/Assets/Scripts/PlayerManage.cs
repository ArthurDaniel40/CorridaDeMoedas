using System;
using UnityEngine;

public static class PlayerobserverManage
{
    public static event Action<int> Vida;
    public static event Action<int> MoedasAtualizadas;

    public static void EnviarAtualizacaoDeMoedas(int minhasMoedas)
    {
        MoedasAtualizadas?.Invoke(minhasMoedas);
    }
    public static void EnviarAtualizacaoDeVidas(int VidasAtualizadas)
    {
        Vida?.Invoke(VidasAtualizadas);
    }
}