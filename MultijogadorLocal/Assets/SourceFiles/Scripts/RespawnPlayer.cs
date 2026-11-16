using UnityEngine;
using Unity.Cinemachine;

namespace StarterAssets
{
    [RequireComponent(typeof(CharacterController))]
    public class RespawnPlayer : MonoBehaviour
    {
        [Header("Respawn")]
        public float yThreshold = -5f;

        public CinemachineCamera vCam;
        public AudioClip respawnSound;

        private Vector3 _startingPosition;
        private Quaternion _startingRotation;

        private CharacterController _characterController;
        private ThirdPersonController _thirdPersonController;

        private void Start()
        {
            _startingPosition = transform.position;
            _startingRotation = transform.rotation;

            _characterController =
                GetComponent<CharacterController>();

            _thirdPersonController =
                GetComponent<ThirdPersonController>();
        }

        private void Update()
        {
            if (transform.position.y < yThreshold)
            {
                Respawn();
            }
        }

        private void Respawn()
        {
            // Desativa o CharacterController para
            // permitir reposicionamento direto.
            _characterController.enabled = false;

            transform.position = _startingPosition;
            transform.rotation = _startingRotation;

            if (_thirdPersonController != null)
            {
                // Remove velocidades residuais.
                _thirdPersonController.ResetarMovimento();

                // Restaura a orientacao da camera.
                _thirdPersonController.ResetCameraRotation(
                    _startingRotation.eulerAngles.y
                );
            }

            _characterController.enabled = true;

            if (respawnSound != null)
            {
                AudioSource.PlayClipAtPoint(
                    respawnSound,
                    transform.position
                );
            }
        }
    }
}