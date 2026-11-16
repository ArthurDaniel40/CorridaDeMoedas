
using UnityEngine;

namespace StarterAssets
{
    [RequireComponent(typeof(ThirdPersonController))]
    public class RobotKnockback : MonoBehaviour
    {
        [Header("Empurrao horizontal")]
        [SerializeField, Min(0.01f)]
        private float desaceleracaoHorizontal = 12f;

        [SerializeField, Min(0.01f)]
        private float velocidadeHorizontalMaxima = 18f;

        [SerializeField, Min(0f)]
        private float velocidadeMinima = 0.1f;

        [Header("Impulso vertical")]
        [SerializeField, Min(0.01f)]
        private float impulsoVerticalMaximo = 12f;

        private ThirdPersonController controlador;
        private Vector3 velocidadeHorizontal;

        public bool EstaSendoEmpurrado =>
            velocidadeHorizontal.sqrMagnitude >
            velocidadeMinima * velocidadeMinima;

        private void Awake()
        {
            controlador = GetComponent<ThirdPersonController>();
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

            float vertical = Mathf.Clamp(
                impulso.y,
                0f,
                impulsoVerticalMaximo
            );

            controlador.AplicarImpulsoVertical(vertical);

            Debug.Log(
                $"{name}: knockback horizontal={velocidadeHorizontal}; " +
                $"vertical={vertical:F2}",
                this
            );
        }

        public Vector3 ObterDeslocamentoHorizontal(float deltaTime)
        {
            if (!EstaSendoEmpurrado)
            {
                velocidadeHorizontal = Vector3.zero;
                return Vector3.zero;
            }

            Vector3 deslocamento =
                velocidadeHorizontal * deltaTime;

            velocidadeHorizontal = Vector3.MoveTowards(
                velocidadeHorizontal,
                Vector3.zero,
                desaceleracaoHorizontal * deltaTime
            );

            return deslocamento;
        }

        public void ResetarImpulso()
        {
            velocidadeHorizontal = Vector3.zero;
        }
    }
}
