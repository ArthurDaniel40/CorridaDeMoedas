using System;
using Unity.Tutorials.Core.Editor;
using UnityEngine;
using UnityEngine.EventSystems;

public class ClasseGerenciadora : MonoBehaviour
{
    public static int VidasAtualizadas;
    public static int minhasMoedas = 0;
    // public bool EmColisao;
    //public static event Action OnMoedaColetada;
    //  public void TocouNaMoeda()
    // {
    //    OnMoedaColetada?.Invoke();
    // }

    private void OnTriggerEnter(Collider OutroObjeto)
    {
        if (OutroObjeto.tag == "Moeda")
        {
            minhasMoedas++;
           
            PlayerobserverManage.EnviarAtualizacaoDeMoedas(minhasMoedas);
           
            Destroy(OutroObjeto.gameObject);
        }
    }
}