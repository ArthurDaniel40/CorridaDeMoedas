using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

public class GerenciadorTeclado : MonoBehaviour
{
    private PlayerInputManager manager;

    void Start()
    {
        manager = GetComponent<PlayerInputManager>();
        // A câmera geral deve renderizar antes das duas câmeras de tela dividida.
        foreach (var raiz in gameObject.scene.GetRootGameObjects())
        {
            if (raiz.TryGetComponent(out Camera cameraGeral))
                cameraGeral.depth = -10f;
        }
        if (TelaRobos.Selecionados && Keyboard.current != null)
        {
            Entrar(0, "Jogador1");
            Entrar(1, "Jogador2");
        }
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame || Keyboard.current.numpad1Key.wasPressedThisFrame)
            Entrar(0, "Jogador1");
        if (Keyboard.current.digit2Key.wasPressedThisFrame || Keyboard.current.numpad2Key.wasPressedThisFrame)
            Entrar(1, "Jogador2");
    }

    private void Entrar(int indice, string esquema)
    {
        if (PlayerInput.GetPlayerByIndex(indice) != null)
            return;

        PlayerInput jogador = manager.JoinPlayer(indice, -1, esquema, Keyboard.current);
        if (jogador != null && jogador.TryGetComponent(out ThirdPersonController robo))
        {
            foreach (var ouvinte in jogador.transform.root.GetComponentsInChildren<AudioListener>(true))
                ouvinte.enabled = false;
            robo.DefinirPlayerID(indice + 1);
            var dados = indice == 0 ? TelaRobos.Jogador1 : TelaRobos.Jogador2;
            if (dados != null)
                robo.ConfigurarRobo(dados, indice == 1 && dados == TelaRobos.Jogador1);
        }
    }
}
