using UnityEngine;
using UnityEngine.InputSystem;

public class GerenciadorTeclado : MonoBehaviour
{
    private PlayerInputManager manager;

    void Start()
    {
        manager = GetComponent<PlayerInputManager>();
    }

    void Update()
    {
     
        if (Keyboard.current == null) return;

     
        if (Keyboard.current.digit1Key.wasPressedThisFrame && manager.playerCount < 1)
        {
            manager.JoinPlayer(0, -1, "Jogador1", Keyboard.current);
            Debug.Log("Jogador 1 entrou!");
        }
        
        if (Keyboard.current.digit2Key.wasPressedThisFrame && manager.playerCount < 2)
        {
            manager.JoinPlayer(1, -1, "Jogador2", Keyboard.current);
            Debug.Log("Jogador 2 entrou!");
        }
    }
}
