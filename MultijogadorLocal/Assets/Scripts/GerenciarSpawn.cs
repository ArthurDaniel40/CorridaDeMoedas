using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(BoxCollider))]
public class GerenciadorSpawn : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject prefabEstrela;
    [SerializeField] private GameObject prefabEsfera;

    [Header("Estrelas")]
    [SerializeField] private float intervaloEstrelas = 8f;
    [SerializeField] private int maxEstrelas = 3;

    [Header("Esferas")]
    [SerializeField] private float intervaloEsferas = 3f;
    [SerializeField] private int maxEsferas = 8;

    [Header("Configuracoes")]
    [SerializeField] private float distanciaMinima = 1f;

    private BoxCollider areaSpawn;

    private float timerEstrelas;
    private float timerEsferas;

    private List<GameObject> estrelas = new List<GameObject>();
    private List<GameObject> esferas = new List<GameObject>();

    private void Awake()
    {
        areaSpawn = GetComponent<BoxCollider>();
    }

    public void ReiniciarRound()
    {
        foreach (GameObject estrela in estrelas)
            Destroy(estrela);
        foreach (GameObject esfera in esferas)
            Destroy(esfera);

        estrelas.Clear();
        esferas.Clear();
        timerEstrelas = timerEsferas = 0f;
    }

    private void Update()
    {
        estrelas.RemoveAll(objeto => objeto == null);
        esferas.RemoveAll(objeto => objeto == null);

        timerEstrelas += Time.deltaTime;
        timerEsferas += Time.deltaTime;

        if (timerEstrelas >= intervaloEstrelas)
        {
            timerEstrelas = 0f;

            if (estrelas.Count < maxEstrelas)
                Spawnar(prefabEstrela, estrelas);
        }

        if (timerEsferas >= intervaloEsferas)
        {
            timerEsferas = 0f;

            if (esferas.Count < maxEsferas)
                Spawnar(prefabEsfera, esferas);
        }
    }

    private Vector3 PosicaoAleatoria()
    {
        Vector3 centro = areaSpawn.center;
        Vector3 metade = areaSpawn.size / 2f;

        Vector3 posicaoLocal = new Vector3(
            Random.Range(centro.x - metade.x, centro.x + metade.x),
            centro.y,
            Random.Range(centro.z - metade.z, centro.z + metade.z)
        );

        return transform.TransformPoint(posicaoLocal);
    }

    private void Spawnar(GameObject prefab, List<GameObject> lista)
    {
        if (prefab == null)
            return;

        // Tenta encontrar uma posicao livre.
        for (int tentativa = 0; tentativa < 20; tentativa++)
        {
            Vector3 posicao = PosicaoAleatoria();

            if (!PosicaoLivre(posicao))
                continue;

            GameObject novoObjeto = Instantiate(
                prefab,
                posicao,
                prefab.transform.rotation
            );

            lista.Add(novoObjeto);
            return;
        }
    }

    private bool PosicaoLivre(Vector3 posicao)
    {
        foreach (GameObject estrela in estrelas)
        {
            if (estrela != null &&
                Vector3.Distance(posicao, estrela.transform.position)
                < distanciaMinima)
            {
                return false;
            }
        }

        foreach (GameObject esfera in esferas)
        {
            if (esfera != null &&
                Vector3.Distance(posicao, esfera.transform.position)
                < distanciaMinima)
            {
                return false;
            }
        }

        return true;
    }
}
