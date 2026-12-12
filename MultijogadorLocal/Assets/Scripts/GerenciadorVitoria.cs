using TMPro;
using UnityEngine;

public class GerenciadorVitoria : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textoPlacar;
    [SerializeField] private GameObject painelResultado;
    [SerializeField] private TextMeshProUGUI textoResultado;

    private GerenciadorRounds partida;

    private void OnEnable()
    {
        // A GUI é carregada de forma aditiva pela cena da arena.
        partida = FindAnyObjectByType<GerenciadorRounds>();
        if (partida == null)
        {
            painelResultado.SetActive(false);
            return;
        }

        partida.Atualizado += AtualizarInterface;
        AtualizarInterface();
    }

    private void OnDisable()
    {
        if (partida != null)
            partida.Atualizado -= AtualizarInterface;
    }

    private void AtualizarInterface()
    {
        textoPlacar.text =
            $"<color=#62E8FF>J1  {partida.VitoriasJ1}</color>     " +
            $"<size=74%>ROUND {partida.RoundAtual}</size>     " +
            $"<color=#FFBE65>{partida.VitoriasJ2}  J2</color>";

        painelResultado.SetActive(partida.Estado != GerenciadorRounds.Fase.EmJogo);
        switch (partida.Estado)
        {
            case GerenciadorRounds.Fase.AguardandoJogadores:
                textoResultado.text = "Aguardando os dois jogadores\n<size=65%>Use 1 e 2 para entrar</size>";
                break;
            case GerenciadorRounds.Fase.Intervalo:
                textoResultado.text = partida.VencedorDoRound == 0
                    ? "Empate!\n<size=65%>Vamos repetir o round</size>"
                    : $"Jogador {partida.VencedorDoRound} venceu o round!";
                break;
            case GerenciadorRounds.Fase.Encerrada:
                textoResultado.text = $"Jogador {partida.VencedorDoRound} venceu a partida!\n" +
                    "<size=65%>Pressione F ou Enter para jogar de novo</size>";
                break;
        }
    }
}
