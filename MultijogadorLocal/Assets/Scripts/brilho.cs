using UnityEngine;
using UnityEngine.UI;

public class OpacidadeObjeto : MonoBehaviour
{
    public Slider slider;
    public Renderer objetoRenderer;
    public Renderer objetoRenderer1;

    private Material material;

    public OpacidadeObjeto(Renderer objetoRenderer1)
    {
        this.objetoRenderer1 = objetoRenderer1;
    }

    void Start()
    {
        material = objetoRenderer.material;
        
        material.SetFloat("_Mode", 3);

        material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        material.SetInt("_ZWrite", 0);

        material.DisableKeyword("_ALPHATEST_ON");
        material.EnableKeyword("_ALPHABLEND_ON");
        material.DisableKeyword("_ALPHAPREMULTIPLY_ON");

        material.renderQueue = 3000;

        slider.minValue = 0f;
        slider.maxValue = 0.7f;

        slider.onValueChanged.AddListener(MudarOpacidade);
        
        material = objetoRenderer.material;
        
        material.SetFloat("_Mode", 3);

        material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        material.SetInt("_ZWrite", 0);

        material.DisableKeyword("_ALPHATEST_ON");
        material.EnableKeyword("_ALPHABLEND_ON");
        material.DisableKeyword("_ALPHAPREMULTIPLY_ON");

        material.renderQueue = 3000;

        slider.minValue = 0f;
        slider.maxValue = 0.7f;

        slider.onValueChanged.AddListener(MudarOpacidade);
    }

    void MudarOpacidade(float valor)
    {
        Color cor = material.color;
        cor.a = valor;
        material.color = cor;
    }
}