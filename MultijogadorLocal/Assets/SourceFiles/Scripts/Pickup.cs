using UnityEngine;
using StarterAssets;

public class Pickup : MonoBehaviour
{
    [Header("Effects")]
    public GameObject particleEffectPrefab;

    [Header("Motion Settings")]
    public float rotationSpeed = 100f;
    public float bobbingAmount = 0.1f;
    public float bobbingSpeed = 1f;

    private Vector3 startPosition;
    private float timer;

    private bool coletada = false;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        transform.Rotate(
            Vector3.up,
            rotationSpeed * Time.deltaTime,
            Space.World
        );

        timer += Time.deltaTime * bobbingSpeed;

        float newY =
            startPosition.y + Mathf.Sin(timer) * bobbingAmount;

        transform.position = new Vector3(
            transform.position.x,
            newY,
            transform.position.z
        );
    }

    void OnTriggerEnter(Collider other)
    {
        if (coletada)
            return;

        ThirdPersonController jogador =
            other.GetComponentInParent<ThirdPersonController>();

        if (jogador == null || jogador.PlayerId <= 0)
            return;

        coletada = true;

        EstrelasObserver.RegistrarEstrela(jogador.PlayerId);

        Debug.Log(
            $"Jogador {jogador.PlayerId} coletou uma estrela!"
        );

        if (particleEffectPrefab != null)
        {
            Instantiate(
                particleEffectPrefab,
                transform.position,
                Quaternion.identity
            );
        }

        Destroy(gameObject);
    }
}