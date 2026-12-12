using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GerenciadorVitoria : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textoPlacar;
    [SerializeField] private GameObject painelResultado;
    [SerializeField] private TextMeshProUGUI textoResultado;

    private GerenciadorRounds partida;
    [SerializeField] private TextMeshProUGUI[] valores;
    [SerializeField] private Slider[] barras;

    private void Awake()
    {
        // O Canvas em Screen Space Overlay dispensa a câmera da cena aditiva.
        foreach (var raiz in gameObject.scene.GetRootGameObjects())
        {
            if (raiz.TryGetComponent(out Camera cameraGUI))
                cameraGUI.enabled = false;
            if (raiz.TryGetComponent(out AudioListener ouvinte))
                ouvinte.enabled = false;
        }
    }

    private void OnEnable()
    {
        partida = FindAnyObjectByType<GerenciadorRounds>();
        if (partida == null) return;
        partida.Atualizado += AtualizarInterface;
        EstrelasObserver.EstrelasAtualizadas += AtualizarColeta;
        PlayerobserverManage.MoedasAtualizadas += AtualizarColeta;
        AtualizarInterface();
    }

    private void OnDisable()
    {
        if (partida != null) partida.Atualizado -= AtualizarInterface;
        EstrelasObserver.EstrelasAtualizadas -= AtualizarColeta;
        PlayerobserverManage.MoedasAtualizadas -= AtualizarColeta;
    }

    private void Update()
    {
        if (partida == null) return;
        for (int i = 0; i < 2; i++)
        {
            barras[i].normalizedValue = partida.Carga(i + 1);
        }
    }

    private void AtualizarColeta(int id, int quantidade)
    {
        if (id < 1 || id > 2) return;
        valores[id-1].text = $"J{id}    Estrelas {EstrelasObserver.ObterEstrelas(id)}/{GerenciadorRounds.Meta}    Moedas {PlayerobserverManage.ObterMoedas(id)}";
    }

    private void AtualizarInterface()
    {
        AtualizarColeta(1, 0);
        AtualizarColeta(2, 0);
        textoPlacar.text = $"J1  {partida.VitoriasJ1}     Round {partida.RoundAtual}     {partida.VitoriasJ2}  J2";
        painelResultado.SetActive(partida.Estado != GerenciadorRounds.Fase.EmJogo);
        switch (partida.Estado)
        {
            case GerenciadorRounds.Fase.AguardandoJogadores:
                textoResultado.text = "Aguardando jogadores...";
                break;
            case GerenciadorRounds.Fase.Intervalo:
                textoResultado.text = $"Jogador {partida.VencedorDoRound} venceu o round!";
                break;
            case GerenciadorRounds.Fase.Encerrada:
                textoResultado.text = $"Jogador {partida.VencedorDoRound} venceu a partida!";
                break;
        }
    }
}
