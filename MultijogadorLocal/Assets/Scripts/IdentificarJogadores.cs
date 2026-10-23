using UnityEngine;
using UnityEngine.InputSystem;
using StarterAssets;

public class IdentificadorJogadores : MonoBehaviour
{
    [SerializeField]
    private PlayerInputManager gerenciador;

    
    private int proximoID = 1;

    private void AoEntrarJogador(PlayerInput jogadorInput)
    {
        ThirdPersonController controlador =
            jogadorInput.GetComponent<ThirdPersonController>();

        if (controlador == null)
        {
            controlador =
                jogadorInput.GetComponentInChildren<ThirdPersonController>(true);
        }

        if (controlador == null)
        {
            Debug.LogError(
                "ThirdPersonController não encontrado!", jogadorInput
            );
            return;
        }

        controlador.DefinirPlayerID(proximoID);

        Debug.Log(
            $"Jogador recebeu ID: {controlador.PlayerId}"
        );

        proximoID++;
    }

}