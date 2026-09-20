using UnityEngine;
using UnityEngine.InputSystem;

public class SeguirJogador : MonoBehaviour
{
    private Transform jogadorPai;
    private Vector3 offsetFixo;

    void Start()
    {
        // 1. Guarda a referência do robô pai
        jogadorPai = transform.parent;

        if (jogadorPai != null)
        {
            // 2. Calcula e grava a distância exata em que você montou a câmera no Prefab.
            // Se no Prefab ela já está atrás e no alto, ela vai memorizar essa posição!
            offsetFixo = transform.position - jogadorPai.position;

            // 3. Remove o vínculo de hierarquia para que a rotação do robô não afete a câmera de jeito nenhum
            transform.SetParent(null);
        }

        // 4. Configura o Split-Screen manual perfeitamente
        PlayerInput input = jogadorPai.GetComponent<PlayerInput>();
        if (input != null)
            ConfigurarTela(input.playerIndex);
    }

    void LateUpdate()
    {
        if (jogadorPai == null) return;

        // 5. A câmera apenas desliza para a nova posição do robô, mantendo o recuo inicial do início do jogo
        transform.position = jogadorPai.position + offsetFixo;
    }

    void ConfigurarTela(int idDoJogador)
    {
        Camera cam = GetComponent<Camera>();
        if (cam != null)
        {
            if (idDoJogador == 0)
                cam.rect = new Rect(0f, 0f, 0.5f, 1f); // Metade Esquerda
            else
                cam.rect = new Rect(0.5f, 0f, 0.5f, 1f); // Metade Direita
        }
    }
}