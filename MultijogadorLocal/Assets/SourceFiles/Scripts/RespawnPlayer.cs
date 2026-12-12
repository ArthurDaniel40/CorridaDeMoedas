using UnityEngine;
using Unity.Cinemachine;

namespace StarterAssets
{
    [RequireComponent(typeof(CharacterController), typeof(ThirdPersonController))]
    public class RespawnPlayer : MonoBehaviour
    {
        [Tooltip("Altura abaixo da qual o robô está fora da arena.")]
        public float yThreshold = -5f;
        public CinemachineCamera vCam;
        public AudioClip respawnSound;

        public bool RespawnAutomatico { get; set; } = true;
        public bool Pronto => controlador != null && controlador.didStart;
        public bool ForaDaArena => transform.position.y < yThreshold;
        public bool AcaoPressionada => ataque != null && ataque.AcaoPressionada;

        private Vector3 posicaoInicial;
        private Quaternion rotacaoInicial;
        private CharacterController personagem;
        private ThirdPersonController controlador;
        private RobotAttack ataque;

        private void Awake()
        {
            posicaoInicial = transform.position;
            rotacaoInicial = transform.rotation;
            personagem = GetComponent<CharacterController>();
            controlador = GetComponent<ThirdPersonController>();
            ataque = GetComponent<RobotAttack>();
        }

        private void Update()
        {
            // Enquanto o segundo jogador não entrou, uma queda só reposiciona o robô.
            if (RespawnAutomatico && ForaDaArena)
            {
                Reposicionar();
                if (respawnSound != null)
                    AudioSource.PlayClipAtPoint(respawnSound, transform.position);
            }
        }

        public void IniciarRound(Transform inicio)
        {
            RespawnAutomatico = false;
            posicaoInicial = inicio.position;
            rotacaoInicial = inicio.rotation;
            Reposicionar();
            controlador.ResetarBonusDeVelocidade();
            if (ataque != null)
                ataque.ReiniciarRecarga();
        }

        private void Reposicionar()
        {
            personagem.enabled = false;
            transform.SetPositionAndRotation(posicaoInicial, rotacaoInicial);
            personagem.enabled = true;
            controlador.ReiniciarMovimento();
        }
    }
}
