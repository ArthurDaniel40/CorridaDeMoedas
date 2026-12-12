using System;
using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInputManager))]
public class GerenciadorRounds : MonoBehaviour
{
    public enum Fase { AguardandoJogadores, EmJogo, Intervalo, Encerrada }

    [SerializeField] private Transform inicioJ1;
    [SerializeField] private Transform inicioJ2;
    [SerializeField] private GerenciadorSpawn coletaveis;
    [SerializeField, Min(0.5f)] private float segundosEntreRounds = 1.8f;

    private const int VitoriasParaVencer = 2;
    private RespawnPlayer jogador1;
    private RespawnPlayer jogador2;
    private float fimDoIntervalo;
    private float escalaAntesDaPausa;

    public event Action Atualizado;
    public Fase Estado { get; private set; }
    public int VitoriasJ1 { get; private set; }
    public int VitoriasJ2 { get; private set; }
    public int RoundAtual { get; private set; } = 1;
    public int VencedorDoRound { get; private set; }

    // O PlayerInputManager da arena usa Send Messages e índices a partir de zero.
    private void OnPlayerJoined(PlayerInput entrada)
    {
        if (!entrada.TryGetComponent(out RespawnPlayer robo))
            return;

        if (entrada.playerIndex == 0)
            jogador1 = robo;
        else if (entrada.playerIndex == 1)
            jogador2 = robo;
    }

    private void OnPlayerLeft(PlayerInput entrada)
    {
        if (entrada.playerIndex == 0)
            jogador1 = null;
        else if (entrada.playerIndex == 1)
            jogador2 = null;
        else
            return;

        VoltarAEspera();
    }

    private void OnDisable()
    {
        VoltarAEspera();
    }

    private void VoltarAEspera()
    {
        RetomarTempo();
        if (jogador1 != null) jogador1.RespawnAutomatico = true;
        if (jogador2 != null) jogador2.RespawnAutomatico = true;
        VitoriasJ1 = VitoriasJ2 = VencedorDoRound = 0;
        RoundAtual = 1;
        Estado = Fase.AguardandoJogadores;
        Atualizado?.Invoke();
    }

    private void LateUpdate()
    {
        if (jogador1 == null || jogador2 == null)
            return;

        if (Estado == Fase.AguardandoJogadores)
        {
            // As câmeras de tela dividida guardam seus deslocamentos em Start.
            if (jogador1.Pronto && jogador2.Pronto)
                IniciarRound();
            return;
        }

        if (Estado == Fase.EmJogo)
        {
            // Os dois controladores já se moveram. Duas quedas no mesmo quadro empatam.
            bool caiuJ1 = jogador1.ForaDaArena;
            bool caiuJ2 = jogador2.ForaDaArena;
            if (caiuJ1 || caiuJ2)
                FinalizarRound(caiuJ1, caiuJ2);
            return;
        }

        if (Estado == Fase.Intervalo && Time.unscaledTime < fimDoIntervalo)
            return;

        if (Estado == Fase.Encerrada)
        {
            if (!jogador1.AcaoPressionada && !jogador2.AcaoPressionada)
                return;

            VitoriasJ1 = VitoriasJ2 = 0;
        }

        IniciarRound();
    }

    private void IniciarRound()
    {
        RetomarTempo();
        RoundAtual = VitoriasJ1 + VitoriasJ2 + 1;
        VencedorDoRound = 0;
        PlayerobserverManage.ResetarMoedas();
        EstrelasObserver.ResetarEstrelas();
        coletaveis.ReiniciarRound();
        jogador1.IniciarRound(inicioJ1);
        jogador2.IniciarRound(inicioJ2);
        Estado = Fase.EmJogo;
        Atualizado?.Invoke();
    }

    private void FinalizarRound(bool caiuJ1, bool caiuJ2)
    {
        if (!caiuJ1)
        {
            VencedorDoRound = 1;
            VitoriasJ1++;
        }
        else if (!caiuJ2)
        {
            VencedorDoRound = 2;
            VitoriasJ2++;
        }

        Estado = VitoriasJ1 >= VitoriasParaVencer || VitoriasJ2 >= VitoriasParaVencer
            ? Fase.Encerrada
            : Fase.Intervalo;
        fimDoIntervalo = Time.unscaledTime + segundosEntreRounds;
        escalaAntesDaPausa = Time.timeScale;
        Time.timeScale = 0f;
        Atualizado?.Invoke();
    }

    private void RetomarTempo()
    {
        if (Estado == Fase.Intervalo || Estado == Fase.Encerrada)
            Time.timeScale = escalaAntesDaPausa;
    }
}
