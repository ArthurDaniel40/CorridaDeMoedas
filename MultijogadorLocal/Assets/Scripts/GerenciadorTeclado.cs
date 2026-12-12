using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

public class GerenciadorTeclado : MonoBehaviour
{
    private PlayerInputManager manager;

    void Start()
    {
        manager = GetComponent<PlayerInputManager>();
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
            Entrar(0, "Jogador1");
        if (Keyboard.current.digit2Key.wasPressedThisFrame)
            Entrar(1, "Jogador2");
    }

    private void Entrar(int indice, string esquema)
    {
        if (PlayerInput.GetPlayerByIndex(indice) != null)
            return;

        PlayerInput jogador = manager.JoinPlayer(indice, -1, esquema, Keyboard.current);
        if (jogador != null && jogador.TryGetComponent(out ThirdPersonController robo))
            robo.DefinirPlayerID(indice + 1);
    }
}
