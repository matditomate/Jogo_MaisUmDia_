
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class OndaMindfulnessUI : MaskableGraphic
{
    [Header("Movimento da Onda")]

    [SerializeField, Range(20, 300)]
    private int segmentos = 60;

    [SerializeField, Min(0f)]
    private float amplitude = 32f;

    [SerializeField, Min(0f)]
    private float variacaoAmplitude = 8f;

    [SerializeField, Min(0.1f)]
    private float quantidadeOndas = 3f;

    [SerializeField, Min(0f)]
    private float velocidade = 1.8f;

    [SerializeField, Min(0.1f)]
    private float velocidadeRespiracao = 0.8f;

    [Header("Aparencia")]

    [SerializeField, Min(0.5f)]
    private float espessuraLinha = 2.5f;

    [SerializeField, Range(0f, 1f)]
    private float intensidadeBrilho = 0.65f;

    [SerializeField, Range(0.01f, 0.4f)]
    private float suavizacaoExtremidades = 0.1f;

    [Header("Particulas")]

    [SerializeField]
    private bool mostrarParticulas = true;

    [SerializeField, Range(0, 50)]
    private int quantidadeParticulas = 16;

    [SerializeField, Min(0.5f)]
    private float tamanhoParticulas = 2f;

    [SerializeField, Min(0f)]
    private float distanciaParticulas = 22f;

    [SerializeField, Range(0f, 1f)]
    private float opacidadeParticulas = 0.5f;

    [Header("Aparencia Durante a Partida")]

    [SerializeField, Range(0f, 1f)]
    private float opacidadeLinhaGuia = 0.30f;

    [SerializeField, Range(0f, 1f)]
    private float opacidadeLinhaLimite = 0.22f;

    [SerializeField, Range(0.5f, 1.5f)]
    private float deslocamentoTransicao = 1f;

    private float tempo;
    private float fatorOnda = 1f;
    private float acumuladorAtualizacao;

    private float progressoTransicao;
    private Color corDestino;

    private PercursoMindfulnessUI percursoVisual;

    private enum TipoLinha
    {
        OndaInicial,
        Historico,
        Guia,
        Limite
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        raycastTarget = false;

        RestaurarVisualInicial();
    }

    public void RestaurarVisualInicial()
    {
        tempo = 0f;
        acumuladorAtualizacao = 0f;

        fatorOnda = 1f;
        progressoTransicao = 0f;

        percursoVisual = null;

        SetVerticesDirty();
    }

    public void DefinirFatorOnda(float valor)
    {
        fatorOnda = Mathf.Clamp01(valor);
    }

    public void DefinirTransicao(
        float progresso,
        Color destino)
    {
        progressoTransicao =
            Mathf.Clamp01(progresso);

        corDestino = destino;
    }

    public void IniciarVisualPartida(
        PercursoMindfulnessUI percurso)
    {
        percursoVisual = percurso;

        progressoTransicao = 1f;

        SetVerticesDirty();
    }

    private void Update()
    {
        if (!Application.isPlaying)
            return;

        if (percursoVisual != null &&
            !percursoVisual.Jogando)
        {
            return;
        }

        float delta = Time.unscaledDeltaTime;

        tempo += delta;
        acumuladorAtualizacao += delta;

        const float intervalo = 1f / 30f;

        if (acumuladorAtualizacao < intervalo)
            return;

        acumuladorAtualizacao %= intervalo;

        SetVerticesDirty();
    }

    private Vector2 CalcularPonto(
        float progresso,
        TipoLinha tipo)
    {
        Rect area = rectTransform.rect;

        progresso = Mathf.Clamp01(progresso);

        float x = Mathf.Lerp(
            area.xMin,
            area.xMax,
            progresso
        );

        float y = area.center.y;

        if (tipo == TipoLinha.Limite)
        {
            y = area.yMax - 10f;
        }
        else if (tipo == TipoLinha.Historico)
        {
            float desvio =
                percursoVisual.ObterDesvioVisual(
                    progresso
                );

            y = Mathf.Lerp(
                area.center.y,
                area.yMax - 10f,
                desvio
            );
        }
        else if (tipo == TipoLinha.OndaInicial)
        {
            float amplitudeAtual =
                amplitude +
                Mathf.Sin(
                    tempo * velocidadeRespiracao
                ) * variacaoAmplitude;

            amplitudeAtual = Mathf.Clamp(
                amplitudeAtual,
                0f,
                area.height * 0.35f
            );

            amplitudeAtual *= fatorOnda;

            float envelope = Mathf.Pow(
                Mathf.Max(
                    0f,
                    Mathf.Sin(progresso * Mathf.PI)
                ),
                0.45f
            );

            // A região ondulada desaparece
            // progressivamente da direita para a esquerda.

            const float larguraSuavizacao = 0.25f;

            float fronteira = Mathf.Lerp(
                1f,
                -larguraSuavizacao,
                progressoTransicao
            );

            float mascaraTransicao = 1f -
                Mathf.SmoothStep(
                    0f,
                    1f,
                    (progresso - fronteira) /
                    larguraSuavizacao
                );

            // Deslocamento da fase para a esquerda
            // durante a transição.

            float deslocamentoFase =
                progressoTransicao *
                Mathf.PI * 2f *
                quantidadeOndas *
                deslocamentoTransicao;

            float fase =
                progresso * Mathf.PI * 2f *
                quantidadeOndas -
                tempo * velocidade +
                deslocamentoFase;

            y +=
                Mathf.Sin(fase) *
                amplitudeAtual *
                envelope *
                mascaraTransicao;
        }

        return new Vector2(x, y);
    }

    private float CalcularFade(float progresso)
    {
        float margem = Mathf.Max(
            0.01f,
            suavizacaoExtremidades
        );

        float entrada = Mathf.SmoothStep(
            0f,
            1f,
            progresso / margem
        );

        float saida = Mathf.SmoothStep(
            0f,
            1f,
            (1f - progresso) / margem
        );

        return entrada * saida;
    }

    private Color ObterCorLinha(
        float progresso,
        TipoLinha tipo)
    {
        switch (tipo)
        {
            case TipoLinha.Historico:

                return percursoVisual.ObterCorVisual(
                    percursoVisual.ObterDesvioVisual(
                        progresso
                    )
                );

            case TipoLinha.Guia:

                return percursoVisual.ObterCorVisual(0f);

            case TipoLinha.Limite:

                return percursoVisual.ObterCorVisual(1f);

            default:

                return Color.Lerp(
                    color,
                    corDestino,
                    Mathf.SmoothStep(
                        0f,
                        1f,
                        progressoTransicao
                    )
                );
        }
    }

    private float EntradaVisualPartida()
    {
        if (percursoVisual == null)
            return 0f;

        return Mathf.SmoothStep(
            0f,
            1f,
            percursoVisual.TempoDecorridoVisual / 0.65f
        );
    }

    protected override void OnPopulateMesh(
        VertexHelper vh)
    {
        vh.Clear();

        if (percursoVisual == null)
        {
            DesenharLinhaComBrilho(
                vh,
                TipoLinha.OndaInicial,
                1f,
                1f
            );
        }
        else
        {
            DesenharPartida(vh);
        }

        if (mostrarParticulas)
        {
            DesenharParticulas(vh);
        }
    }

    private void DesenharPartida(VertexHelper vh)
    {
        float entrada = EntradaVisualPartida();

        float opacidadeGuia = Mathf.Lerp(
            1f,
            opacidadeLinhaGuia,
            entrada
        );

        // Linha de referência central.

        DesenharLinhaComBrilho(
            vh,
            TipoLinha.Guia,
            1f,
            opacidadeGuia
        );

        // Limite superior discreto.

        DesenharLinha(
            vh,
            TipoLinha.Limite,
            1f,
            1f,
            opacidadeLinhaLimite * entrada
        );

        // Histórico da consciência.

        float progresso =
            percursoVisual.ProgressoVisual;

        DesenharLinhaComBrilho(
            vh,
            TipoLinha.Historico,
            progresso,
            1f
        );

        // Marcador luminoso da consciência.

        Vector2 ponta = CalcularPonto(
            progresso,
            TipoLinha.Historico
        );

        Color cor = ObterCorLinha(
            progresso,
            TipoLinha.Historico
        );

        cor.a *= entrada;

        float tamanho = Mathf.Min(
            percursoVisual.TamanhoMarcadorVisual,
            espessuraLinha * 2f
        );

        Color corBrilho = cor;

        corBrilho.a *=
            intensidadeBrilho * 0.35f;

        DesenharQuadrado(
            vh,
            ponta,
            tamanho + 5f,
            corBrilho
        );

        DesenharQuadrado(
            vh,
            ponta,
            tamanho,
            cor
        );
    }

    private void DesenharLinhaComBrilho(
        VertexHelper vh,
        TipoLinha tipo,
        float progressoFinal,
        float opacidade)
    {
        if (intensidadeBrilho > 0f)
        {
            DesenharLinha(
                vh,
                tipo,
                progressoFinal,
                espessuraLinha + 6f,
                opacidade *
                intensidadeBrilho * 0.15f
            );
        }

        DesenharLinha(
            vh,
            tipo,
            progressoFinal,
            espessuraLinha,
            opacidade
        );
    }

    private void DesenharLinha(
        VertexHelper vh,
        TipoLinha tipo,
        float progressoFinal,
        float largura,
        float opacidade)
    {
        if (progressoFinal <= 0.00001f ||
            opacidade <= 0f)
        {
            return;
        }

        int total;

        if (tipo == TipoLinha.Historico)
        {
            total = Mathf.Max(
                2,
                Mathf.CeilToInt(
                    120 * progressoFinal
                )
            );
        }
        else if (tipo == TipoLinha.OndaInicial)
        {
            total = Mathf.Max(2, segmentos);
        }
        else
        {
            total = 20;
        }

        int inicio = vh.currentVertCount;

        float passo = progressoFinal / total;

        for (int i = 0; i <= total; i++)
        {
            float progresso =
                i / (float)total *
                progressoFinal;

            Vector2 ponto = CalcularPonto(
                progresso,
                tipo
            );

            Vector2 anterior = CalcularPonto(
                Mathf.Max(0f, progresso - passo),
                tipo
            );

            Vector2 proximo = CalcularPonto(
                Mathf.Min(
                    progressoFinal,
                    progresso + passo
                ),
                tipo
            );

            Vector2 direcao =
                (proximo - anterior).normalized;

            Vector2 normal = new Vector2(
                -direcao.y,
                direcao.x
            );

            Vector2 deslocamento =
                normal * largura * 0.5f;

            Color cor = ObterCorLinha(
                progresso,
                tipo
            );

            cor.a *=
                opacidade *
                CalcularFade(progresso);

            AdicionarVertice(
                vh,
                ponto + deslocamento,
                cor
            );

            AdicionarVertice(
                vh,
                ponto - deslocamento,
                cor
            );

            if (i < total)
            {
                int indice = inicio + i * 2;

                vh.AddTriangle(
                    indice,
                    indice + 1,
                    indice + 2
                );

                vh.AddTriangle(
                    indice + 2,
                    indice + 1,
                    indice + 3
                );
            }
        }
    }

    private void DesenharParticulas(VertexHelper vh)
    {
        for (int i = 0; i < quantidadeParticulas; i++)
        {
            float progresso =
                (i + 1f) /
                (quantidadeParticulas + 1f);

            progresso += Mathf.Sin(
                tempo * 0.65f + i * 2.1f
            ) * 0.012f;

            progresso = Mathf.Clamp01(progresso);

            TipoLinha tipo = TipoLinha.OndaInicial;

            if (percursoVisual != null)
            {
                tipo =
                    progresso <= percursoVisual.ProgressoVisual
                    ? TipoLinha.Historico
                    : TipoLinha.Guia;
            }

            Vector2 posicao = CalcularPonto(
                progresso,
                tipo
            );

            posicao.y += Mathf.Sin(
                tempo * 0.7f + i * 8.2f
            ) * distanciaParticulas;

            posicao.x =
                Mathf.Round(posicao.x / 2f) * 2f;

            posicao.y =
                Mathf.Round(posicao.y / 2f) * 2f;

            float pulsacao =
                0.5f +
                Mathf.Sin(tempo * 1.4f + i) *
                0.5f;

            Color cor = ObterCorLinha(
                progresso,
                tipo
            );

            cor.a *=
                opacidadeParticulas *
                Mathf.Lerp(0.2f, 1f, pulsacao) *
                CalcularFade(progresso);

            if (tipo == TipoLinha.OndaInicial)
            {
                cor.a *= fatorOnda;
            }
            else if (tipo == TipoLinha.Guia)
            {
                cor.a *= Mathf.Lerp(
                    1f,
                    0.45f,
                    EntradaVisualPartida()
                );
            }

            float tamanho = tamanhoParticulas;

            if (i % 4 == 0)
            {
                tamanho *= 2f;
            }

            DesenharQuadrado(
                vh,
                posicao,
                tamanho,
                cor
            );
        }
    }

    private void DesenharQuadrado(
        VertexHelper vh,
        Vector2 centro,
        float tamanho,
        Color cor)
    {
        int indice = vh.currentVertCount;

        float metade = tamanho * 0.5f;

        AdicionarVertice(
            vh,
            centro + new Vector2(-metade, -metade),
            cor
        );

        AdicionarVertice(
            vh,
            centro + new Vector2(-metade, metade),
            cor
        );

        AdicionarVertice(
            vh,
            centro + new Vector2(metade, metade),
            cor
        );

        AdicionarVertice(
            vh,
            centro + new Vector2(metade, -metade),
            cor
        );

        vh.AddTriangle(
            indice,
            indice + 1,
            indice + 2
        );

        vh.AddTriangle(
            indice + 2,
            indice + 3,
            indice
        );
    }

    private void AdicionarVertice(
        VertexHelper vh,
        Vector2 posicao,
        Color cor)
    {
        UIVertex vertice = UIVertex.simpleVert;

        vertice.position = new Vector3(
            posicao.x,
            posicao.y,
            0f
        );

        vertice.color = cor;

        vh.AddVert(vertice);
    }
}
