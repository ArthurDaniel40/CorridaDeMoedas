using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSetup : MonoBehaviour
{
    private void Start()
    {
        // Pega o componente PlayerInput do objeto atual
        PlayerInput playerInput = GetComponent<PlayerInput>();
        
        // Encontra a câmera que deve pertencer a este jogador específico
        // (Altere a lógica abaixo para encontrar a câmera correta do seu jogador)
        Camera playerCamera = GetComponentInChildren<Camera>(); 

        if (playerCamera != null && playerInput != null)
        {
            // Associa manualmente a câmera ao PlayerInput
            playerInput.camera = playerCamera;
        }
    }
}