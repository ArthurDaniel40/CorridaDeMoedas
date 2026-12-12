
using UnityEngine;
using UnityEngine.InputSystem;
using StarterAssets;

public class RobotAttack : MonoBehaviour
{
    [Header("Input System")]
    [SerializeField] private string nomeAcaoAtaque = "Attack";

    [Header("Ataque")]
    [SerializeField] private float alcanceAtaque = 2.5f;
    [SerializeField] private float tempoRecarga = 1.5f;

    [Header("Força do impulso")]
    [SerializeField] private float forcaBase = 7f;
    [SerializeField] private float forcaPorMoeda = 1.5f;
    [SerializeField] private float impulsoVertical = 4f;
    [SerializeField] private float impulsoVerticalPorMoeda = 0.4f;

    [Header("Variação pela distância")]
    [SerializeField] private float multiplicadorDistanciaMinimo = 0.9f;
    [SerializeField] private float multiplicadorDistanciaMaximo = 1.1f;

    private PlayerInput playerInput;
    private InputAction acaoAtaque;
    private ThirdPersonController controlador;

    private float proximoAtaque;

    public bool AcaoPressionada => acaoAtaque != null && acaoAtaque.WasPressedThisFrame();

    public void ReiniciarRecarga()
    {
        proximoAtaque = 0f;
    }

    // O PlayerInput prepara a cópia das ações de cada jogador em OnEnable.
    private void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        controlador = GetComponent<ThirdPersonController>();

        if (playerInput == null)
        {
            Debug.LogError(
                "RobotAttack precisa de um PlayerInput!",
                this
            );
            return;
        }

        acaoAtaque = playerInput.actions.FindAction(
            nomeAcaoAtaque,
            false
        );

        if (acaoAtaque == null)
        {
            Debug.LogError(
                $"A ação '{nomeAcaoAtaque}' não foi encontrada " +
                "no Input Actions.",
                this
            );
        }
    }

    private void Update()
    {
        if (Time.timeScale == 0f || controlador == null)
            return;

        if (!AcaoPressionada)
            return;

        if (Time.time < proximoAtaque)
            return;

        Atacar();
    }

    private void Atacar()
    {
        Collider[] objetos = Physics.OverlapSphere(
            transform.position,
            alcanceAtaque
        );

        ThirdPersonController alvo = null;
        float menorDistancia = float.MaxValue;

        foreach (Collider objeto in objetos)
        {
            ThirdPersonController outro =
                objeto.GetComponentInParent<ThirdPersonController>();

            if (outro == null || outro == controlador)
                continue;

            float distancia = Vector3.Distance(transform.position, outro.transform.position);

            if (distancia < menorDistancia)
            {
                menorDistancia = distancia;
                alvo = outro;
            }
        }

        if (alvo == null)
        {
            Debug.Log($"Jogador {controlador.PlayerId}: nenhum adversário no alcance.");
            return;
        }

        RobotKnockback knockback = alvo.GetComponent<RobotKnockback>();

        if (knockback == null)
        {
            Debug.LogWarning("O adversário não possui RobotKnockback.", alvo);
            return;
        }

        int moedas = PlayerobserverManage.ObterMoedas(controlador.PlayerId
        );

        float proximidade = 1f - Mathf.Clamp01(menorDistancia / alcanceAtaque
        );

        float multiplicadorDistancia = Mathf.Lerp(multiplicadorDistanciaMinimo, multiplicadorDistanciaMaximo, proximidade
        );

        float forcaHorizontal =
            (forcaBase + moedas * forcaPorMoeda)
            * multiplicadorDistancia;

        float forcaVertical =
            (impulsoVertical + moedas * impulsoVerticalPorMoeda)
            * multiplicadorDistancia;

        // Direção horizontal entre os dois robôs.
        // O adversário sempre será empurrado para longe do atacante.
        Vector3 direcao = alvo.transform.position - transform.position;
        direcao.y = 0f;

        if (direcao.sqrMagnitude < 0.001f)
        {
            direcao = transform.forward;
            direcao.y = 0f;
        }

        direcao.Normalize();
        Debug.Log(
            $"Direção do ataque: X={direcao.x:F2}, Z={direcao.z:F2}"
        );

        Vector3 impulso =
            direcao * forcaHorizontal +
            Vector3.up * forcaVertical;

        knockback.ReceberImpulso(impulso);

        proximoAtaque = Time.time + tempoRecarga;

        Debug.Log(
            $"Atacante: {controlador.PlayerId} | " +
            $"Moedas: {moedas} | " +
            $"Direção: {direcao} | " +
            $"Força horizontal: {forcaHorizontal:F2} | " +
            $"Força vertical: {forcaVertical:F2}"
        );
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            alcanceAtaque
        );
    }
}
