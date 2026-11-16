
using UnityEngine;
using UnityEngine.InputSystem;
using StarterAssets;

[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(ThirdPersonController))]
public class RobotAttack : MonoBehaviour
{
    [Header("Input System")]
    [SerializeField]
    private string nomeAcaoAtaque = "Attack";

    [Header("Ataque")]
    [SerializeField, Min(0.1f)]
    private float alcanceAtaque = 2.5f;

    [SerializeField, Min(0f)]
    private float tempoRecarga = 1.5f;

    [Header("Forca do impulso")]
    [SerializeField] private float forcaBase = 7f;
    [SerializeField] private float forcaPorMoeda = 1.5f;
    [SerializeField] private float impulsoVertical = 4f;
    [SerializeField] private float impulsoVerticalPorMoeda = 0.4f;

    [Header("Variacao pela distancia")]
    [SerializeField]
    private float multiplicadorDistanciaMinimo = 0.9f;

    [SerializeField]
    private float multiplicadorDistanciaMaximo = 1.1f;

    private PlayerInput playerInput;
    private InputAction acaoAtaque;
    private ThirdPersonController controlador;

    private float proximoAtaque;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        controlador = GetComponent<ThirdPersonController>();

        acaoAtaque = playerInput.actions.FindAction(
            nomeAcaoAtaque,
            false
        );

        if (acaoAtaque == null)
        {
            Debug.LogError(
                $"A acao '{nomeAcaoAtaque}' nao foi encontrada.",
                this
            );
        }
    }

    private void Update()
    {
        if (acaoAtaque == null || controlador == null)
            return;

        if (!acaoAtaque.WasPressedThisFrame())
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

            float distancia = Vector3.Distance(
                transform.position,
                outro.transform.position
            );

            if (distancia < menorDistancia)
            {
                menorDistancia = distancia;
                alvo = outro;
            }
        }

        // A recarga comeca mesmo quando o ataque erra.
        proximoAtaque = Time.time + tempoRecarga;

        if (alvo == null)
        {
            Debug.Log(
                $"Jogador {controlador.PlayerId}: " +
                "nenhum adversario no alcance."
            );
            return;
        }

        RobotKnockback knockback =
            alvo.GetComponent<RobotKnockback>();

        if (knockback == null)
        {
            Debug.LogWarning(
                "O adversario nao possui RobotKnockback.",
                alvo
            );
            return;
        }

        int moedas = PlayerobserverManage.ObterMoedas(
            controlador.PlayerId
        );

        // Quanto mais proximo, maior a forca.
        float proximidade = 1f - Mathf.Clamp01(
            menorDistancia / alcanceAtaque
        );

        float multiplicadorDistancia = Mathf.Lerp(
            multiplicadorDistanciaMinimo,
            multiplicadorDistanciaMaximo,
            proximidade
        );

        float forcaHorizontal =
            (forcaBase + moedas * forcaPorMoeda) *
            multiplicadorDistancia;

        float forcaVertical =
            (impulsoVertical +
             moedas * impulsoVerticalPorMoeda) *
            multiplicadorDistancia;

        // Usa a direcao para a qual o atacante olha.
        Vector3 direcao = transform.forward;
        direcao.y = 0f;

        if (direcao.sqrMagnitude < 0.0001f)
            direcao = Vector3.forward;

        direcao.Normalize();

        // Combina impulso horizontal e vertical.
        Vector3 impulso =
            direcao * forcaHorizontal +
            Vector3.up * forcaVertical;

        knockback.ReceberImpulso(impulso);

        Debug.Log(
            $"Atacante: {controlador.PlayerId} | " +
            $"Alvo: {alvo.PlayerId} | " +
            $"Moedas: {moedas} | " +
            $"Direcao: {direcao} | " +
            $"Horizontal: {forcaHorizontal:F2} | " +
            $"Vertical: {forcaVertical:F2}"
        );
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            alcanceAtaque
        );

        Gizmos.DrawRay(
            transform.position + Vector3.up,
            transform.forward * alcanceAtaque
        );
    }
}
