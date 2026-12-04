
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class IluminacaoMindfulnessUI : MaskableGraphic
{
    [Header("Referencias")]

    [SerializeField]
    private PercursoMindfulnessUI percurso;

    [Header("Aparencia")]

    [SerializeField, Min(1f)]
    private float larguraBrilho = 65f;

    [SerializeField, Range(0f, 1f)]
    private float intensidadeMinima = 0.12f;

    [SerializeField, Range(0f, 1f)]
    private float intensidadeMaxima = 0.42f;

    [SerializeField, Min(0.1f)]
    private float velocidadeTransicao = 4f;

    [Header("Cores")]

    [SerializeField]
    private Color corFoco =
        new Color32(101, 229, 184, 255);

    [SerializeField]
    private Color corAlerta =
        new Color32(237, 177, 68, 255);

    [SerializeField]
    private Color corPerigo =
        new Color32(242, 46, 56, 255);

    private const float Intervalo = 1f / 30f;

    private float acumulador;
    private Color corAtual;
    private Color32 ultimaCorAplicada;

    protected override void OnEnable()
    {
        base.OnEnable();

        raycastTarget = false;

        acumulador = 0f;

        corAtual = corFoco;
        corAtual.a = 0f;

        ultimaCorAplicada = corAtual;

        canvasRenderer.SetColor(corAtual);
    }

    private void LateUpdate()
    {
        if (!Application.isPlaying ||
            percurso == null)
        {
            return;
        }

        acumulador += Time.unscaledDeltaTime;

        if (acumulador < Intervalo)
            return;

        float delta = acumulador;

        acumulador = 0f;

        Color corAlvo = corAtual;

        if (percurso.Jogando)
        {
            float desvio = 1f -
                Mathf.Clamp01(percurso.Concentracao);

            corAlvo = ObterCor(desvio);

            corAlvo.a = Mathf.Lerp(
                intensidadeMinima,
                intensidadeMaxima,
                desvio
            );
        }
        else
        {
            corAlvo.a = 0f;
        }

        float suavizacao = 1f - Mathf.Exp(
            -velocidadeTransicao * delta
        );

        corAtual = Color.Lerp(
            corAtual,
            corAlvo,
            suavizacao
        );

        if (!percurso.Jogando &&
            corAtual.a < 0.002f)
        {
            corAtual.a = 0f;
        }

        Color32 novaCor = corAtual;

        if (novaCor.Equals(ultimaCorAplicada))
            return;

        ultimaCorAplicada = novaCor;

        canvasRenderer.SetColor(corAtual);
    }

    private Color ObterCor(float desvio)
    {
        if (desvio < 0.5f)
        {
            return Color.Lerp(
                corFoco,
                corAlerta,
                desvio * 2f
            );
        }

        return Color.Lerp(
            corAlerta,
            corPerigo,
            (desvio - 0.5f) * 2f
        );
    }

    protected override void OnPopulateMesh(
        VertexHelper vh)
    {
        vh.Clear();

        if (!Application.isPlaying)
            return;

        Rect area = rectTransform.rect;

        if (area.width <= 0f ||
            area.height <= 0f)
        {
            return;
        }

        float largura = Mathf.Min(
            larguraBrilho,
            Mathf.Min(
                area.width,
                area.height
            ) * 0.49f
        );

        AdicionarContorno(vh, area, 0f, 1f);

        AdicionarContorno(
            vh, area, largura * 0.2f, 0.58f
        );

        AdicionarContorno(
            vh, area, largura * 0.45f, 0.22f
        );

        AdicionarContorno(
            vh, area, largura * 0.75f, 0.05f
        );

        AdicionarContorno(
            vh, area, largura, 0f
        );

        for (int camada = 0; camada < 4; camada++)
        {
            int externo = camada * 4;
            int interno = externo + 4;

            for (int lado = 0; lado < 4; lado++)
            {
                int proximo = (lado + 1) % 4;

                vh.AddTriangle(
                    externo + lado,
                    externo + proximo,
                    interno + proximo
                );

                vh.AddTriangle(
                    externo + lado,
                    interno + proximo,
                    interno + lado
                );
            }
        }
    }

    private void AdicionarContorno(
        VertexHelper vh,
        Rect area,
        float margem,
        float alpha)
    {
        float esquerda = area.xMin + margem;
        float direita = area.xMax - margem;
        float inferior = area.yMin + margem;
        float superior = area.yMax - margem;

        Color cor = new Color(
            1f, 1f, 1f, alpha
        );

        vh.AddVert(
            new Vector3(esquerda, inferior, 0f),
            cor,
            Vector2.zero
        );

        vh.AddVert(
            new Vector3(esquerda, superior, 0f),
            cor,
            Vector2.zero
        );

        vh.AddVert(
            new Vector3(direita, superior, 0f),
            cor,
            Vector2.zero
        );

        vh.AddVert(
            new Vector3(direita, inferior, 0f),
            cor,
            Vector2.zero
        );
    }
}
