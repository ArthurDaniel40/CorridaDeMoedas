using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CarregarCenaController : MonoBehaviour
{
    public void CarregarSegundaCena()
    {
        SceneManager.LoadScene("GUI", LoadSceneMode.Additive);
    }

    private void Start()
    {
        CarregarSegundaCena();
    }
}