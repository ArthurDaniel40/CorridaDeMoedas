using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TelaRobos : MonoBehaviour
{
    [SerializeField] private RoboData[] modelos;
    [SerializeField] private bool telaFinal;

    public static RoboData Jogador1 { get; private set; }
    public static RoboData Jogador2 { get; private set; }
    public static bool Selecionados => Jogador1 != null && Jogador2 != null;
    private static string resultado;
    private readonly int[] indices = { 0, 1 };
    private readonly bool[] prontos = new bool[2];
    private readonly TextMeshProUGUI[] fichas = new TextMeshProUGUI[2];
    private readonly Image[] cores = new Image[2];
    private InputActionMap mapa;

    public static void MostrarVitoria(int jogador, int pontos1, int pontos2)
    {
        RoboData robo = jogador == 1 ? Jogador1 : Jogador2;
        string nome = robo != null ? robo.name : "Robô";
        resultado = $"Jogador {jogador} venceu!\n{nome}\n\nJ1   {pontos1}   x   {pontos2}   J2";
        SceneManager.LoadScene("Vitoria");
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        var fundo = InterfaceJogo.Painel(transform, "Tela", 0, 0, 1, 1);
        mapa = new InputActionMap("Selecao");
        if (telaFinal)
        {
            InterfaceJogo.Texto(fundo, "Resultado", .05f, .2f, .95f, .8f, 46).text = resultado;
            var voltar = mapa.AddAction("Voltar", InputActionType.Button, "<Keyboard>/enter");
            voltar.AddBinding("<Keyboard>/f");
            voltar.performed += _ => SceneManager.LoadScene("SelecaoRobos");
        }
        else
        {
            Jogador1 = Jogador2 = null;
            InterfaceJogo.Texto(fundo, "Título", 0, .8f, 1, .95f, 48).text = "Escolha seu robô";
            InterfaceJogo.Texto(fundo, "Regra", .02f, .04f, .98f, .18f, 28).text =
                "Ganhe 2 rounds de 5 estrelas para vencer.";
            Configurar(0, "a", "d", "f");
            Configurar(1, "leftArrow", "rightArrow", "enter");
            Atualizar();
        }
        mapa.Enable();

        void Configurar(int id, string esquerda, string direita, string confirmar)
        {
            float x = id * .5f;
            var amostra = InterfaceJogo.Painel(fundo, "Cor do robô", x+.20f, .73f, x+.30f, .76f);
            cores[id] = amostra.GetComponent<Image>();
            fichas[id] = InterfaceJogo.Texto(fundo, $"J{id+1}", x+.015f, .2f, x+.485f, .72f, 32);
            mapa.AddAction($"Anterior{id}", InputActionType.Button, "<Keyboard>/" + esquerda)
                .performed += _ => Mudar(id, -1);
            mapa.AddAction($"Proximo{id}", InputActionType.Button, "<Keyboard>/" + direita)
                .performed += _ => Mudar(id, 1);
            var acao = mapa.AddAction($"Confirmar{id}", InputActionType.Button, "<Keyboard>/" + confirmar);
            acao.AddBinding($"<Keyboard>/{id + 1}");
            acao.AddBinding($"<Keyboard>/numpad{id + 1}");
            acao.performed += _ => Confirmar(id);
        }
    }

    private void Mudar(int id, int passo)
    {
        if (prontos[id]) return;
        indices[id] = (indices[id] + passo + modelos.Length) % modelos.Length;
        Atualizar();
    }

    private void Confirmar(int id)
    {
        prontos[id] = !prontos[id];
        Atualizar();
        if (!prontos[0] || !prontos[1]) return;
        Jogador1 = modelos[indices[0]];
        Jogador2 = modelos[indices[1]];
        SceneManager.LoadScene("GetStarted_Scene");
    }

    private void Atualizar()
    {
        for (int i = 0; i < 2; i++)
        {
            var robo = modelos[indices[i]];
            Color cor = i == 1 && indices[0] == indices[1] ? robo.secundaria : robo.principal;
            cores[i].color = cor;
            string estado = prontos[i] ? "Pronto" : "Escolhendo...";
            fichas[i].text = $"Jogador {i+1}\n<b>{robo.name}</b>\n\n" +
                $"Velocidade: {robo.velocidade:0.0}\nFor\u00e7a: {robo.forca:0.0}\n\n{estado}";
        }
    }

    private void OnDestroy() => mapa?.Dispose();
}

public static class InterfaceJogo
{
    public static RectTransform Painel(Transform pai, string nome, float x, float y, float direita, float topo)
    {
        var objeto = new GameObject(nome, typeof(RectTransform), typeof(Image));
        var rect = (RectTransform)objeto.transform;
        rect.SetParent(pai, false);
        rect.anchorMin = new Vector2(x, y);
        rect.anchorMax = new Vector2(direita, topo);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        objeto.GetComponent<Image>().color = new Color(.18f, .18f, .18f, 1f);
        return rect;
    }

    public static TextMeshProUGUI Texto(Transform pai, string nome, float x, float y, float direita, float topo, int tamanho)
    {
        var texto = new GameObject(nome, typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
        var rect = texto.rectTransform;
        rect.SetParent(pai, false);
        rect.anchorMin = new Vector2(x, y);
        rect.anchorMax = new Vector2(direita, topo);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        texto.alignment = TextAlignmentOptions.Center;
        texto.enableAutoSizing = true;
        texto.fontSizeMin = 10;
        texto.fontSizeMax = tamanho;
        texto.raycastTarget = false;
        return texto;
    }
}
