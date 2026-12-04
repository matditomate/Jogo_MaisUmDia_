
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(CanvasRenderer))]
public class PercursoMindfulnessUI : MaskableGraphic
{
    [Header("Configuracoes da Partida")]

    [SerializeField, Min(1f)]
    private float duracaoPartida = 50f;

    [SerializeField, Min(0f)]
    private float tempoInicialFocado = 2.6f;

    [SerializeField]
    private float tempoMinDesvio = 1.8f;

    [SerializeField]
    private float tempoMaxDesvio = 3.5f;

    [SerializeField]
    private float velocidadeSubida = 0.85f;

    [SerializeField]
    private float aceleracaoSubida = 0.55f;

    [SerializeField]
    private float limiteDesvio = 3.2f;

    [Header("Aparencia")]

    [SerializeField]
    private float espessuraLinha = 2.5f;

    [SerializeField]
    private float tamanhoConsciencia = 7f;

    [SerializeField]
    private Color corFoco =
        new Color32(101, 229, 184, 255);

    [SerializeField]
    private Color corAlerta =
        new Color32(237, 177, 68, 255);

    [SerializeField]
    private Color corPerigo =
        new Color32(242, 46, 56, 255);

    [Header("Recuperacao do Foco")]

    [SerializeField]
    private RectTransform botaoFoco;

    [SerializeField]
    private Image preenchimentoFoco;

    [SerializeField]
    private TMP_Text textoFoco;

    [SerializeField, Min(0.1f)]
    private float tempoSegurarFoco = 3f;

    [SerializeField, Min(0f)]
    private float tempoBloqueio = 0.85f;

    [SerializeField, Range(0.01f, 0.5f)]
    private float percentualMostrarBotao = 0.12f;

    private bool segurandoFoco;
    private bool botaoJaMostrado;

    private float tempoSegurando;
    private float bloqueioRestante;

    private float alturaInicioFoco;
    private float velocidadeInicioFoco;

    private int ultimoDecimo = -1;

    [Header("Resultado da Partida")]

    [SerializeField, Range(0.01f, 0.30f)]
    private float toleranciaFinalMax = 0.10f;

    [Header("Sons do Minigame")]
    [SerializeField] private AudioSource somMindfulness;
    [SerializeField] private AudioClip somGanhou;
    [SerializeField] private AudioClip somPerdeu;

    public enum ResultadoPartida
    {
        Nenhum,
        Vitoria,
        FocoIncompleto,
        FocoPerdido
    }

    public ResultadoPartida ResultadoAtual
    {
        get;
        private set;
    }

    public float ConcentracaoFinal
    {
        get;
        private set;
    }

    public event System.Action<ResultadoPartida>
        PartidaFinalizada;

    private const int Amostras = 120;

    private readonly float[] alturas =
        new float[Amostras + 1];

    private float tempo;
    private float altura;
    private float velocidadeY;
    private float momentoDesvio;
    private float acumulador;

    private int ultimaAmostra;

    private bool desenhar;
    private bool jogando;
    private bool desviando;

    public float Concentracao =>
        1f - Mathf.Clamp01(
            altura / Mathf.Max(0.01f, limiteDesvio)
        );

    public float TempoRestante =>
        Mathf.Max(0f, duracaoPartida - tempo);

    public bool Jogando => jogando;

    private bool visualExterno;

    public float ProgressoVisual =>
        Mathf.Clamp01(
            tempo / Mathf.Max(0.01f, duracaoPartida)
        );

    public float TempoDecorridoVisual => tempo;

    public float TamanhoMarcadorVisual =>
        tamanhoConsciencia;

    public void UsarVisualExterno()
    {
        visualExterno = true;
        SetVerticesDirty();
    }

    public Color ObterCorVisual(float desvioNormalizado)
    {
        return ObterCor(
            Mathf.Clamp01(desvioNormalizado) * limiteDesvio
        );
    }

    public float ObterDesvioVisual(float progresso)
    {
        progresso = Mathf.Clamp(
            progresso, 0f, ProgressoVisual
        );

        float amostra = progresso * Amostras;

        int indice = Mathf.Min(
            Mathf.FloorToInt(amostra),
            ultimaAmostra
        );

        float valor;

        if (indice < ultimaAmostra)
        {
            valor = Mathf.Lerp(
                alturas[indice],
                alturas[indice + 1],
                amostra - indice
            );
        }
        else
        {
            float pUltima =
                ultimaAmostra / (float)Amostras;

            float intervalo =
                ProgressoVisual - pUltima;

            valor = intervalo > 0.00001f
                ? Mathf.Lerp(
                    alturas[ultimaAmostra],
                    altura,
                    (progresso - pUltima) / intervalo
                )
                : altura;
        }

        return Mathf.Clamp01(
            valor / Mathf.Max(0.01f, limiteDesvio)
        );
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        raycastTarget = false;
    }

    public void IniciarPercurso()
    {
        if (somMindfulness != null) somMindfulness.Play();
        if (!Application.isPlaying)
            return;

        tempo = 0f;
        altura = 0f;

        ResultadoAtual = ResultadoPartida.Nenhum;
        ConcentracaoFinal = 1f;

        velocidadeY = 0f;
        acumulador = 0f;
        ultimaAmostra = 0;

        alturas[0] = 0f;

        desviando = false;
        desenhar = true;
        jogando = true;

        segurandoFoco = false;
        tempoSegurando = 0f;
        bloqueioRestante = 0f;

        OcultarBotaoFoco();

        momentoDesvio =
            tempoInicialFocado +
            Random.Range(
                tempoMinDesvio,
                tempoMaxDesvio
            );

        if (!visualExterno)
            SetVerticesDirty();
    }

    private void Update()
    {
        if (!Application.isPlaying || !jogando)
            return;

        float tempoAnterior = tempo;
        float alturaAnterior = altura;

        tempo = Mathf.Min(
            duracaoPartida,
            tempo + Time.deltaTime
        );

        float delta = tempo - tempoAnterior;

        float margemSeguranca = tempoSegurarFoco + 2.2f;

        if (!desviando &&
            tempo >= momentoDesvio &&
            TempoRestante > margemSeguranca)
        {
            desviando = true;
        }
        if (desviando)
        {
            AtualizarDesvio(delta);
        }

        int amostraAtual = Mathf.Clamp(
            Mathf.FloorToInt(
                tempo / duracaoPartida * Amostras
            ),
            0,
            Amostras
        );

        while (ultimaAmostra < amostraAtual)
        {
            ultimaAmostra++;

            float tempoAmostra =
                ultimaAmostra /
                (float)Amostras *
                duracaoPartida;

            float t = Mathf.Clamp01(
                (tempoAmostra - tempoAnterior) /
                Mathf.Max(0.0001f, delta)
            );

            alturas[ultimaAmostra] =
                Mathf.Lerp(
                    alturaAnterior,
                    altura,
                    t
                );
        }

        if (altura >= limiteDesvio)
        {
            Finalizar(ResultadoPartida.FocoPerdido);
            return;
        }

        if (tempo >= duracaoPartida)
        {
            float alturaPermitida =
                limiteDesvio * toleranciaFinalMax;

            if (altura <= alturaPermitida)
            {
                Finalizar(ResultadoPartida.Vitoria);
            }
            else
            {
                Finalizar(ResultadoPartida.FocoIncompleto);
            }

            return;
        }

        acumulador += delta;

        const float intervalo = 1f / 30f;

        if (acumulador >= intervalo)
        {
            acumulador %= intervalo;

            AtualizarVisualFoco();

            if (!visualExterno)
                SetVerticesDirty();
        }
    }


    private void AtualizarDesvio(float delta)
    {
        bloqueioRestante = Mathf.Max(
            0f,
            bloqueioRestante - delta
        );

        if (segurandoFoco && !Input.GetMouseButton(0))
        {
            InterromperFoco();
        }

        if (segurandoFoco)
        {
            tempoSegurando += delta;

            float u = Mathf.Clamp01(
                tempoSegurando / tempoSegurarFoco
            );

            float h00 =
                2f * u * u * u -
                3f * u * u + 1f;

            float h10 =
                u * u * u -
                2f * u * u + u;

            float tangente = Mathf.Clamp(
                velocidadeInicioFoco *
                tempoSegurarFoco * 0.35f,
                -0.5f,
                (limiteDesvio - alturaInicioFoco) * 0.85f
            );

            float novaAltura = Mathf.Clamp(
                h00 * alturaInicioFoco +
                h10 * tangente,
                0f,
                limiteDesvio
            );

            velocidadeY =
                (novaAltura - altura) /
                Mathf.Max(delta, 0.0001f);

            altura = novaAltura;

            if (u >= 1f)
            {
                ConcluirFoco();
            }
        }
        else
        {
            float aceleracaoAtual =
                velocidadeY < 0f
                ? aceleracaoSubida * 2.2f
                : aceleracaoSubida;

            velocidadeY = Mathf.MoveTowards(
                velocidadeY,
                velocidadeSubida,
                aceleracaoAtual * delta
            );

            altura = Mathf.Clamp(
                altura + velocidadeY * delta,
                0f,
                limiteDesvio
            );

            if (altura < 0.02f && velocidadeY < 0f)
            {
                altura = 0.02f;
                velocidadeY = 0f;
            }
        }

        if (desviando &&
            !botaoJaMostrado &&
            altura >= limiteDesvio * percentualMostrarBotao)
        {
            MostrarBotaoFoco();
        }
    }

    private void MostrarBotaoFoco()
    {
        botaoJaMostrado = true;

        if (botaoFoco == null)
        {
            Debug.LogError(
                "[MINDFULNESS] Botao Foco nao configurado."
            );

            return;
        }

        RectTransform area =
            botaoFoco.parent as RectTransform;

        if (area != null)
        {
            float margemX = Mathf.Max(
                0f,
                (area.rect.width -
                botaoFoco.rect.width) * 0.5f
            );

            float margemY = Mathf.Max(
                0f,
                (area.rect.height -
                botaoFoco.rect.height) * 0.5f
            );

            botaoFoco.anchoredPosition = new Vector2(
                Random.Range(-margemX, margemX),
                Random.Range(-margemY, margemY)
            );
        }

        botaoFoco.gameObject.SetActive(true);

        AtualizarVisualFoco();
    }

    public void ComecarSegurarFoco()
    {
        if (!jogando ||
            !desviando ||
            segurandoFoco ||
            bloqueioRestante > 0f ||
            botaoFoco == null ||
            !botaoFoco.gameObject.activeInHierarchy ||
            !Input.GetMouseButton(0))
        {
            return;
        }

        segurandoFoco = true;

        tempoSegurando = 0f;

        alturaInicioFoco = altura;
        velocidadeInicioFoco = velocidadeY;

        ultimoDecimo = -1;

        AtualizarVisualFoco();
    }

    public void SoltarFoco()
    {
        if (!Input.GetMouseButton(0))
        {
            InterromperFoco();
        }
    }

    private void InterromperFoco()
    {
        if (!segurandoFoco)
            return;

        segurandoFoco = false;

        tempoSegurando = 0f;
        bloqueioRestante = tempoBloqueio;

        AtualizarVisualFoco();
    }

    private void ConcluirFoco()
    {
        altura = 0f;
        velocidadeY = 0f;

        desviando = false;
        segurandoFoco = false;

        tempoSegurando = 0f;
        bloqueioRestante = 0f;

        momentoDesvio = tempo + Random.Range(
            tempoMinDesvio,
            tempoMaxDesvio
        );

        OcultarBotaoFoco();
    }

    private void OcultarBotaoFoco()
    {
        botaoJaMostrado = false;
        ultimoDecimo = -1;

        if (botaoFoco != null)
        {
            botaoFoco.gameObject.SetActive(false);
        }
    }

    private void AtualizarVisualFoco()
    {
        if (botaoFoco == null ||
            !botaoFoco.gameObject.activeInHierarchy)
        {
            return;
        }

        float progresso = Mathf.Clamp01(
            tempoSegurando / tempoSegurarFoco
        );

        if (preenchimentoFoco != null)
        {
            float restante = 1f - progresso;

            RectTransform rt =
                preenchimentoFoco.rectTransform;

            rt.anchorMax = new Vector2(
                restante,
                1f
            );

            rt.offsetMax = new Vector2(
                Mathf.Lerp(2f, -2f, restante),
                -2f
            );

            preenchimentoFoco.color =
                bloqueioRestante > 0f
                ? new Color32(150, 45, 50, 255)
                : new Color32(50, 118, 94, 255);
        }

        if (textoFoco == null)
            return;

        if (bloqueioRestante > 0f)
        {
            ultimoDecimo = -1;

            textoFoco.text =
                "FOCO INTERROMPIDO";
        }
        else if (segurandoFoco)
        {
            int decimos = Mathf.CeilToInt(
                Mathf.Max(
                    0f,
                    tempoSegurarFoco - tempoSegurando
                ) * 10f
            );

            if (decimos != ultimoDecimo)
            {
                ultimoDecimo = decimos;

                textoFoco.SetText(
                    "FOCANDO...\n{0:1}s",
                    decimos / 10f
                );
            }
        }
        else
        {
            ultimoDecimo = -1;

            textoFoco.text =
                "FOCAR\n(Segure 3s)";
        }
    }


    private void Finalizar(ResultadoPartida resultado)
    {
        if (!jogando)
            return;

        jogando = false;
        segurandoFoco = false;
        desviando = false;

        ResultadoAtual = resultado;
        ConcentracaoFinal = Concentracao;

        if (somMindfulness != null) somMindfulness.Stop();

        OcultarBotaoFoco();

        if (!visualExterno)
            SetVerticesDirty();

        switch (resultado)
        {
            case ResultadoPartida.Vitoria:
                Debug.Log(
                    "[MINDFULNESS] VITORIA! " +
                    $"Concentracao: {ConcentracaoFinal:P1}"
                );
                if (somMindfulness != null && somGanhou != null) 
                    somMindfulness.PlayOneShot(somGanhou);
                break;

            case ResultadoPartida.FocoIncompleto:
                Debug.Log(
                    "[MINDFULNESS] DERROTA - FOCO INCOMPLETO! " +
                    $"Concentracao: {ConcentracaoFinal:P1}"
                );
                if (somMindfulness != null && somPerdeu != null)
                    somMindfulness.PlayOneShot(somPerdeu);
                break;

            case ResultadoPartida.FocoPerdido:
                
                Debug.Log(
                    "[MINDFULNESS] DERROTA - FOCO PERDIDO! " +
                    "Limite de distracao atingido."
                );
                if (somMindfulness != null && somPerdeu != null)
                    somMindfulness.PlayOneShot(somPerdeu);
                break;
        }

        PartidaFinalizada?.Invoke(resultado);
    }

    private Color ObterCor(float desvio)
    {
        float t = Mathf.Clamp01(
            desvio / Mathf.Max(0.01f, limiteDesvio)
        );

        if (t < 0.5f)
        {
            return Color.Lerp(
                corFoco,
                corAlerta,
                t * 2f
            );
        }

        return Color.Lerp(
            corAlerta,
            corPerigo,
            (t - 0.5f) * 2f
        );
    }

    private Vector2 ObterPonto(
        float progresso,
        float desvio)
    {
        Rect area = rectTransform.rect;

        float x = Mathf.Lerp(
            area.xMin + 8f,
            area.xMax - 8f,
            progresso
        );

        float y = Mathf.Lerp(
            area.center.y,
            area.yMax - 10f,
            Mathf.Clamp01(
                desvio /
                Mathf.Max(0.01f, limiteDesvio)
            )
        );

        return new Vector2(x, y);
    }

    protected override void OnPopulateMesh(
        VertexHelper vh)
    {
        vh.Clear();

        if (!desenhar || visualExterno)
            return;

        Color corGuia =
            new Color(0.55f, 0.65f, 0.62f, 0.3f);

        Color corLimite = corPerigo;
        corLimite.a = 0.35f;

        DesenharSegmento(
            vh,
            ObterPonto(0f, 0f),
            ObterPonto(1f, 0f),
            1f,
            corGuia
        );

        DesenharSegmento(
            vh,
            ObterPonto(0f, limiteDesvio),
            ObterPonto(1f, limiteDesvio),
            1f,
            corLimite
        );

        Vector2 anterior =
            ObterPonto(0f, alturas[0]);

        for (int i = 1; i <= ultimaAmostra; i++)
        {
            Vector2 atual = ObterPonto(
                i / (float)Amostras,
                alturas[i]
            );

            DesenharSegmento(
                vh,
                anterior,
                atual,
                espessuraLinha,
                ObterCor(alturas[i])
            );

            anterior = atual;
        }

        Vector2 ponta = ObterPonto(
            Mathf.Clamp01(tempo / duracaoPartida),
            altura
        );

        Color corAtual = ObterCor(altura);

        DesenharSegmento(
            vh,
            anterior,
            ponta,
            espessuraLinha,
            corAtual
        );

        float metade = tamanhoConsciencia * 0.5f;

        AdicionarQuadrado(
            vh,
            ponta + new Vector2(-metade, -metade),
            ponta + new Vector2(-metade, metade),
            ponta + new Vector2(metade, metade),
            ponta + new Vector2(metade, -metade),
            corAtual
        );
    }

    private void DesenharSegmento(
        VertexHelper vh,
        Vector2 inicio,
        Vector2 fim,
        float largura,
        Color cor)
    {
        Vector2 direcao = fim - inicio;

        if (direcao.sqrMagnitude < 0.0001f)
            return;

        direcao.Normalize();

        Vector2 normal = new Vector2(
            -direcao.y,
            direcao.x
        ) * largura * 0.5f;

        AdicionarQuadrado(
            vh,
            inicio - normal,
            inicio + normal,
            fim + normal,
            fim - normal,
            cor
        );
    }

    private void AdicionarQuadrado(
        VertexHelper vh,
        Vector2 a,
        Vector2 b,
        Vector2 c,
        Vector2 d,
        Color cor)
    {
        int indice = vh.currentVertCount;

        vh.AddVert(a, cor, Vector2.zero);
        vh.AddVert(b, cor, Vector2.zero);
        vh.AddVert(c, cor, Vector2.zero);
        vh.AddVert(d, cor, Vector2.zero);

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

    protected override void OnDisable()
    {
        jogando = false;
        desenhar = false;

        segurandoFoco = false;

        OcultarBotaoFoco();

        base.OnDisable();

        if (somMindfulness != null) somMindfulness.Stop();
        
    }
}
