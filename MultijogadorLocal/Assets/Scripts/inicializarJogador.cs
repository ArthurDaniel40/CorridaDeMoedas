using UnityEngine;
using UnityEngine.InputSystem;
using StarterAssets;

public class InicializarJogador : MonoBehaviour
{
    [Header("Arraste a Câmera interna do Robô aqui:")]
    [SerializeField] private GameObject cameraDoJogador;

    void Start()
    {
        PlayerInput input = GetComponent<PlayerInput>();

        if (input == null || cameraDoJogador == null)
        {
            Debug.LogError("PlayerInput ou câmera não encontrado.", this);
            return;
        }

        int idDoJogador = input.playerIndex;

        // Registra o ID no controlador deste jogador
        ThirdPersonController controller =
            GetComponent<ThirdPersonController>();

        if (controller != null)
        {
            controller.DefinirPlayerID(idDoJogador);
            Debug.Log("Jogador inicializado com ID: " + idDoJogador);
        }
        else
        {
            Debug.LogError("ThirdPersonController não encontrado.", this);
        }

        // Configuração da câmera
        cameraDoJogador.SetActive(true);

        Camera cam = cameraDoJogador.GetComponent<Camera>();

        if (cam != null)
        {
            cameraDoJogador.tag = "MainCamera";

            if (idDoJogador == 0)
                cam.rect = new Rect(0f, 0f, 0.5f, 1f);
            else
                cam.rect = new Rect(0.5f, 0f, 0.5f, 1f);
        }

        var brainAntigo =
            cameraDoJogador.GetComponent<Unity.Cinemachine.CinemachineBrain>();

        if (brainAntigo != null)
            Destroy(brainAntigo);

        var novoBrain =
            cameraDoJogador.AddComponent<Unity.Cinemachine.CinemachineBrain>();

        int meuCanalInt = idDoJogador == 0 ? 1 : 2;

        Unity.Cinemachine.OutputChannels meuCanalCine =
            (Unity.Cinemachine.OutputChannels)meuCanalInt;

        novoBrain.ChannelMask = meuCanalCine;

        var vcams =
            GetComponentsInChildren<Unity.Cinemachine.CinemachineCamera>(true);

        foreach (var vcam in vcams)
        {
            vcam.OutputChannel = meuCanalCine;
            vcam.Follow = transform;
            vcam.LookAt = transform;
        }
    }
}