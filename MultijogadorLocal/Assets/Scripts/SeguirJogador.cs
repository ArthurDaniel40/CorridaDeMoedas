using UnityEngine;
using UnityEngine.InputSystem;

public class SeguirJogador : MonoBehaviour
{
    private Transform jogadorPai;
    private Vector3 offsetFixo;

    void Start()
    {
  
        jogadorPai = transform.parent;

        if (jogadorPai != null)
        {
 
            offsetFixo = transform.position - jogadorPai.position;

         
            transform.SetParent(null);
        }

      
        PlayerInput input = jogadorPai.GetComponent<PlayerInput>();
        if (input != null)
            ConfigurarTela(input.playerIndex);
    }

    void LateUpdate()
    {
        if (jogadorPai == null) return;

        
        transform.position = jogadorPai.position + offsetFixo;
    }

    void ConfigurarTela(int idDoJogador)
    {
        Camera cam = GetComponent<Camera>();
        if (cam != null)
        {
            if (idDoJogador == 0)
                cam.rect = new Rect(0f, 0f, 0.5f, 1f); 
            else
                cam.rect = new Rect(0.5f, 0f, 0.5f, 1f); 
        }
    }
}