using UnityEngine;
using TMPro;

public class GerenciadorVitoria : MonoBehaviour
{
    [Header("Condicao de vitoria")]
    [SerializeField] private int estrelasParaVencer = 5;

    [Header("Interface")]
    [SerializeField] private GameObject painelVitoria;
    [SerializeField] private TextMeshProUGUI textoVitoria;

    private bool partidaEncerrada = false;

    private void Awake()
    {
        EstrelasObserver.ResetarEstrelas();

        if (painelVitoria != null)
            painelVitoria.SetActive(false);
    }

    private void OnEnable()
    {
        EstrelasObserver.EstrelasAtualizadas += VerificarVitoria;
    }

    private void OnDisable()
    {
        EstrelasObserver.EstrelasAtualizadas -= VerificarVitoria;
    }

    private void VerificarVitoria(int idJogador, int quantidade)
    {
        if (partidaEncerrada)
            return;

        if (quantidade < estrelasParaVencer)
            return;

        partidaEncerrada = true;

        Debug.Log($"Jogador {idJogador} venceu!");

        if (textoVitoria != null)
            textoVitoria.text = $"Jogador {idJogador} venceu!";

        if (painelVitoria != null)
            painelVitoria.SetActive(true);

        Time.timeScale = 0f;
    }
}