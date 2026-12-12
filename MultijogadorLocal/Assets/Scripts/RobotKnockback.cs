using UnityEngine;

namespace StarterAssets
{
    public class RobotKnockback : MonoBehaviour
    {
        [Header("Configuração do impulso")]
        [SerializeField] private float desaceleracaoHorizontal = 12f;

        [Header("Limites de segurança")]
        [SerializeField] private float velocidadeHorizontalMaxima = 18f;

        private ThirdPersonController controlador;
        private Vector3 velocidadeHorizontal;

        private void Awake()
        {
            controlador = GetComponent<ThirdPersonController>();

            if (controlador == null)
            {
                Debug.LogError(
                    "RobotKnockback precisa estar no mesmo objeto " +
                    "que ThirdPersonController.",
                    this
                );
            }
        }

        public void ReceberImpulso(Vector3 impulso)
        {
            if (controlador == null)
                return;

            Vector3 horizontal = new Vector3(
                impulso.x,
                0f,
                impulso.z
            );

            velocidadeHorizontal = Vector3.ClampMagnitude(
                horizontal,
                velocidadeHorizontalMaxima
            );

            controlador.AplicarImpulsoVertical(
                Mathf.Min(impulso.y, 9f)
            );

            Debug.Log(
                $"ROBÔ ATINGIDO: {name} | " +
                $"Impulso recebido: {horizontal} | " +
                $"Velocidade armazenada: {velocidadeHorizontal}"
            );
        }

        public void LimparImpulso()
        {
            velocidadeHorizontal = Vector3.zero;
        }

        public Vector3 ObterDeslocamentoHorizontal(float deltaTime)
        {
            Vector3 deslocamento = velocidadeHorizontal * deltaTime;

            velocidadeHorizontal = Vector3.MoveTowards(
                velocidadeHorizontal,
                Vector3.zero,
                desaceleracaoHorizontal * deltaTime
            );

            return deslocamento;
        }
    }
}
