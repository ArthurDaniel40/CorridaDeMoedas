using System;
using System.Collections.Generic;

public static class EstrelasObserver
{
    public static event Action<int, int> EstrelasAtualizadas;

    private static Dictionary<int, int> estrelasPorJogador =
        new Dictionary<int, int>();

    public static void RegistrarEstrela(int idJogador)
    {
        if (idJogador <= 0)
            return;

        if (!estrelasPorJogador.ContainsKey(idJogador))
        {
            estrelasPorJogador[idJogador] = 0;
        }

        estrelasPorJogador[idJogador]++;

        EstrelasAtualizadas?.Invoke(
            idJogador,
            estrelasPorJogador[idJogador]
        );
    }

    public static int ObterEstrelas(int idJogador)
    {
        return estrelasPorJogador.TryGetValue(
            idJogador, out int quantidade
        ) ? quantidade : 0;
    }

    public static void ResetarEstrelas()
    {
        estrelasPorJogador.Clear();

        EstrelasAtualizadas?.Invoke(1, 0);
        EstrelasAtualizadas?.Invoke(2, 0);
    }
}