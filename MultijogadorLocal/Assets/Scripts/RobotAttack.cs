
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

    public float Carga => tempoRecarga <= 0f ? 1f :
        Mathf.Clamp01(1f - (proximoAtaque - Time.time) / tempoRecarga);

    public void DefinirForca(float forca) => forcaBase = forca;

    private bool AcaoPressionada => acaoAtaque != null && acaoAtaque.WasPressedThisFrame();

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

        proximoAtaque = Time.time + tempoRecarga;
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

        int moedas = PlayerobserverManage.ObterMoedas(controlador.PlayerId);
        float proximidade = 1f - Mathf.Clamp01(menorDistancia / alcanceAtaque);
        float fator = Mathf.Lerp(multiplicadorDistanciaMinimo, multiplicadorDistanciaMaximo, proximidade);
        float horizontal = (forcaBase + moedas * forcaPorMoeda) * fator;
        float vertical = (impulsoVertical + moedas * impulsoVerticalPorMoeda) * fator;
        Vector3 frente = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
        knockback.ReceberImpulso(frente * horizontal + Vector3.up * vertical);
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
