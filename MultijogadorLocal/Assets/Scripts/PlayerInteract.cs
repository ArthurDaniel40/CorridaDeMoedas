using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteract : MonoBehaviour
{
  private void OnTriggerEnter(Collider other)
  {
    if (other.CompareTag("Moeda"))
    {
      Event ColetouMoeda  = new Event();
      Debug.Log("Pegou a moeda");
    }
  }
}
