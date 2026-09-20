using System.Collections;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
    [Header("Configuração")]
    public float graus = 90f;
    public float tempo = 1f;

    private bool girando = false;
    private bool estaNoSettings = false;
    
    public void GirarCamera()
    {
        Debug.Log("Botão clicado");

        if (!girando)
        {
            float direcao = estaNoSettings ? -graus : graus;
            
            StartCoroutine(Girar(direcao));
            
            estaNoSettings = !estaNoSettings;
        }
    }

    private IEnumerator Girar(float direcao)
    {
        girando = true;

        Quaternion rotacaoInicial = transform.rotation;

        Quaternion rotacaoFinal =
            rotacaoInicial * Quaternion.Euler(0, direcao, 0);

        float contador = 0f;

        while (contador < tempo)
        {
            contador += Time.deltaTime;

            float t = contador / tempo;

            transform.rotation =
                Quaternion.Lerp(rotacaoInicial, rotacaoFinal, t);

            yield return null;
        }
        
        transform.rotation = rotacaoFinal;

        girando = false;
    }
}