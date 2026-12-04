using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class MecanicaVarrerCasa : MonoBehaviour
{
    [Header("Referencias da cena")]
    [SerializeField] private ProgressoVarrerCasa progressoBarra;
    [SerializeField] private MovimentoChaoVassoura movimentoChao;

    [Header("Tela de vitoria")]
    [SerializeField] private GameObject painelVitoria;

    [Header("Cooldown")]
    [SerializeField, Min(1)]
    private int minutosCooldown = 180;

    [Header("Etapas das sujeiras")]
    [SerializeField] private Sprite[] etapasPoeira = new Sprite[2];
    [SerializeField] private Sprite[] etapasPapel = new Sprite[3];
    [SerializeField] private Sprite[] etapasMancha = new Sprite[4];

    [Header("Vassoura do cursor")]
    [SerializeField] private Sprite vassouraCentro;
    [SerializeField] private Sprite vassouraEsquerda;
    [SerializeField] private Sprite vassouraDireita;
    [SerializeField, Range(0.10f, 0.60f)] private float alturaVassouraProporcional = 0.42f;
    [SerializeField] private float multiplicadorTamanhoVassoura = 1.5f;
    [SerializeField] private GameObject cursorPersonalizadoDoJogo;

    [Header("Dificuldade planejada")]
    [SerializeField] private bool iniciarAutomaticamente = true;
    [SerializeField, Range(1, 3)] private int maximoSujeiras = 3;
    [SerializeField, Min(1f)] private float segundosTravessia = 8f;
    [SerializeField, Min(0.1f)] private float intervaloMinimo = 2.5f;
    [SerializeField, Min(0.1f)] private float intervaloMaximo = 3.5f;
    [SerializeField, Min(5f)] private float distanciaMinimaEsfregada = 28f;
    [SerializeField, Range(0.10f, 0.35f)] private float tamanhoSujeiraProporcional = 0.19f;

    [Header("Suavizacao da vassoura")]
    [SerializeField, Range(0.04f, 0.35f)] private float tempoSuavizacaoVassoura = 0.14f;
    [SerializeField, Range(2f, 20f)] private float movimentoMinimoAnimacao = 8f;

    [Header("Altura de surgimento")]
    [SerializeField, Range(0f, 1f)] private float faixaMinimaVerticalSujeira = 0.18f;
    [SerializeField, Range(0f, 1f)] private float faixaMaximaVerticalSujeira = 0.72f;

    [Header("Margens da vassoura")]
    [SerializeField, Range(0f, 250f)] private float margemHorizontalVassoura = 80f;
    [SerializeField, Range(0f, 250f)] private float margemVerticalVassoura = 120f;

    [Header("Sons do Minigame")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip somVarrendo;
    [SerializeField] private AudioClip somGanhou;
    private bool varrendoSujeiraNesteFrame;

    private class SujeiraAtiva
    {
        public RectTransform retangulo;
        public Image imagem;
        public Sprite[] etapas;
        public int resistencia;
        public int esfregadas;
        public Vector2 ultimaDirecao;
        public float pontos;
    }

    private readonly List<SujeiraAtiva> sujeiras = new List<SujeiraAtiva>();
    private RectTransform area;
    private RectTransform canvasPaiRetangulo;
    private RectTransform cursorRetangulo;
    private Image cursorImagem;
    private Canvas canvasRaiz;
    private Camera cameraUI;
    private bool jogando;
    private bool arrastando;
    private bool cursorPersonalizadoEstavaAtivo;
    private bool visibilidadeCursorSistemaOriginal;
    private bool estadoOriginalRegistrado;
    private bool mouseDentroAnterior;
    private float relogioSpawn;
    private float progressoGanho;
    private Vector2 posicaoAnteriorMouse;
    private Vector2 posicaoAnteriorAnimacaoMouse;
    private Vector2 velocidadeSuavizacao;
    private float movimentoAcumuladoAnimacao;
    private float tempoAmostraAnimacao;
    private SujeiraAtiva alvoEmLimpeza;
    private Vector2 deslocamentoEsfregada;

    private void Awake()
    {
        PrepararReferenciasDeCanvas();
    }

    private void PrepararReferenciasDeCanvas()
    {
        area = GetComponent<RectTransform>();
        canvasPaiRetangulo = transform.parent as RectTransform;
        canvasRaiz = GetComponentInParent<Canvas>();

        if (canvasRaiz != null)
        {
            canvasRaiz = canvasRaiz.rootCanvas;
            cameraUI = canvasRaiz.renderMode == RenderMode.ScreenSpaceOverlay
                ? null : canvasRaiz.worldCamera;
        }
    }

    private void OnEnable()
    {
        if (Application.isPlaying && iniciarAutomaticamente)
            IniciarMinigame();
    }

    public void IniciarMinigame()
    {
        if (!RotinaRobin.PodeIniciarMinigame())
        {
            return;
        }

        if (!Application.isPlaying || !isActiveAndEnabled)
            return;

        if (!CooldownMinigames.PodeJogar(TipoMinigame.VarrerCasa))
        {
            Debug.Log(
                "[VARRER] Minigame temporariamente indisponivel."
            );

            return;
        }

        PrepararReferenciasDeCanvas();

        if (canvasPaiRetangulo == null || canvasRaiz == null)
        {
            Debug.LogWarning("VarrerCasa: nao foi possivel encontrar o Canvas pai.");
            return;
        }

        if (!estadoOriginalRegistrado)
        {
            cursorPersonalizadoEstavaAtivo = cursorPersonalizadoDoJogo != null &&
                                             cursorPersonalizadoDoJogo.activeSelf;
            visibilidadeCursorSistemaOriginal = Cursor.visible;
            estadoOriginalRegistrado = true;
        }

        if (painelVitoria != null)
            painelVitoria.SetActive(false);

        RemoverSujeiras();
        DestruirCursor();
        jogando = true;
        arrastando = false;
        mouseDentroAnterior = false;
        progressoGanho = 0f;
        relogioSpawn = Random.Range(0.7f, 1.3f);
        velocidadeSuavizacao = Vector2.zero;
        movimentoAcumuladoAnimacao = 0f;
        tempoAmostraAnimacao = 0f;

        if (movimentoChao != null)
            movimentoChao.enabled = true;

        PrepararCursor();
        MostrarCursorNormal();
        Debug.Log("VarrerCasa: minigame iniciado.");
    }

    public void VoltarParaSala()
    {
        BloqueioInteracoesMinigame bloqueio =
            GetComponentInParent<BloqueioInteracoesMinigame>();

        if (bloqueio != null)
        {
            bloqueio.Fechar();
        }
        else
        {
            Debug.LogError(
                "VarrerCasa: CanvasVarrerCasa nao encontrado."
            );
        }
    }

    private void OnDisable()
    {
        jogando = false;
        arrastando = false;

        DefinirSomVarrendo(false);

        if (movimentoChao != null)
            movimentoChao.enabled = false;

        RemoverSujeiras();
        DestruirCursor();

        if (painelVitoria != null)
            painelVitoria.SetActive(false);

        RestaurarCursorAoFechar();
    }

    private void Update()
    {
        // Reinicia a verificacao do movimento da vassoura
        varrendoSujeiraNesteFrame = false;

        if (!jogando || area == null ||
            area.rect.width <= 0f ||
            area.rect.height <= 0f)
            return;

        float delta = Time.deltaTime;

        AtualizarSujeiras(delta);
        AtualizarGeracao(delta);
        AtualizarVassouraEEsfregadas();

        if (!jogando)
            return;

        DefinirSomVarrendo(
            varrendoSujeiraNesteFrame &&
            alvoEmLimpeza != null
        );
    }

    private void AtualizarGeracao(float delta)
    {
        relogioSpawn -= delta;
        if (relogioSpawn > 0f)
            return;

        relogioSpawn = Random.Range(
            Mathf.Min(intervaloMinimo, intervaloMaximo),
            Mathf.Max(intervaloMinimo, intervaloMaximo)
        );

        if (sujeiras.Count < maximoSujeiras)
            CriarSujeira();
    }

    private void CriarSujeira()
    {
        int tipo = Random.Range(0, 3);
        Sprite[] etapas = tipo == 0 ? etapasPoeira : tipo == 1 ? etapasPapel : etapasMancha;
        int resistencia = tipo == 0 ? 2 : tipo == 1 ? 3 : 4;
        float pontos = tipo == 0 ? 5f : tipo == 1 ? 10f : 15f;
        string nome = tipo == 0 ? "Poeira" : tipo == 1 ? "Papel" : "Mancha";

        if (etapas == null || etapas.Length == 0 || etapas[0] == null)
        {
            Debug.LogWarning("VarrerCasa: falta o sprite inicial de " + nome + " no Inspector.");
            return;
        }

        float tamanho = Mathf.Clamp(area.rect.height * tamanhoSujeiraProporcional, 32f, 100f);
        float x = area.rect.xMax + tamanho * 0.5f + 12f;
        float margem = tamanho * 0.5f + 12f;
        float limiteInferior = area.rect.yMin + margem;
        float limiteSuperior = area.rect.yMax - margem;
        float fracaoMinima = Mathf.Min(faixaMinimaVerticalSujeira, faixaMaximaVerticalSujeira);
        float fracaoMaxima = Mathf.Max(faixaMinimaVerticalSujeira, faixaMaximaVerticalSujeira);
        float yMinimo = Mathf.Clamp(Mathf.Lerp(area.rect.yMin, area.rect.yMax, fracaoMinima), limiteInferior, limiteSuperior);
        float yMaximo = Mathf.Clamp(Mathf.Lerp(area.rect.yMin, area.rect.yMax, fracaoMaxima), limiteInferior, limiteSuperior);
        float y = yMinimo;
        bool posicaoValida = false;

        for (int tentativa = 0; tentativa < 15; tentativa++)
        {
            y = Random.Range(yMinimo, yMaximo);
            posicaoValida = true;

            for (int i = 0; i < sujeiras.Count; i++)
            {
                Vector2 distancia = new Vector2(x, y) - sujeiras[i].retangulo.anchoredPosition;
                if (distancia.magnitude < tamanho * 1.6f)
                {
                    posicaoValida = false;
                    break;
                }
            }

            if (posicaoValida)
                break;
        }

        if (!posicaoValida)
            return;

        GameObject objeto = new GameObject(
            "Sujeira_" + nome, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image)
        );
        objeto.transform.SetParent(transform, false);

        RectTransform retangulo = objeto.GetComponent<RectTransform>();
        retangulo.anchorMin = new Vector2(0.5f, 0.5f);
        retangulo.anchorMax = new Vector2(0.5f, 0.5f);
        retangulo.pivot = new Vector2(0.5f, 0.5f);
        retangulo.sizeDelta = new Vector2(tamanho, tamanho);
        retangulo.anchoredPosition = new Vector2(x, y);

        Image imagem = objeto.GetComponent<Image>();
        imagem.sprite = etapas[0];
        imagem.preserveAspect = true;
        imagem.raycastTarget = false;

        sujeiras.Add(new SujeiraAtiva
        {
            retangulo = retangulo,
            imagem = imagem,
            etapas = etapas,
            resistencia = resistencia,
            pontos = pontos
        });
    }

    private void AtualizarSujeiras(float delta)
    {
        float velocidade = area.rect.width / Mathf.Max(0.1f, segundosTravessia);

        for (int i = sujeiras.Count - 1; i >= 0; i--)
        {
            SujeiraAtiva sujeira = sujeiras[i];
            if (sujeira.retangulo == null)
            {
                sujeiras.RemoveAt(i);
                continue;
            }

            Vector2 posicao = sujeira.retangulo.anchoredPosition;
            posicao.x -= velocidade * delta;
            sujeira.retangulo.anchoredPosition = posicao;

            if (posicao.x < area.rect.xMin - sujeira.retangulo.rect.width * 0.5f)
            {
                if (alvoEmLimpeza == sujeira)
                    LimparGestoAtual();

                sujeiras.RemoveAt(i);
                Destroy(sujeira.retangulo.gameObject);
            }
        }
    }

    private void PrepararCursor()
    {
        if (vassouraCentro == null)
        {
            Debug.LogWarning("VarrerCasa: associe Vassoura Centro no Inspector.");
            return;
        }

        GameObject objeto = new GameObject(
            "CursorVassoura", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image)
        );
        objeto.transform.SetParent(canvasPaiRetangulo, false);

        cursorRetangulo = objeto.GetComponent<RectTransform>();
        cursorRetangulo.anchorMin = new Vector2(0.5f, 0.5f);
        cursorRetangulo.anchorMax = new Vector2(0.5f, 0.5f);
        cursorRetangulo.pivot = new Vector2(0.5f, 0.5f);

        float altura = area.rect.height * alturaVassouraProporcional * multiplicadorTamanhoVassoura;
        float razao = vassouraCentro.rect.width / vassouraCentro.rect.height;
        if (vassouraEsquerda != null)
            razao = Mathf.Max(razao, vassouraEsquerda.rect.width / vassouraEsquerda.rect.height);
        if (vassouraDireita != null)
            razao = Mathf.Max(razao, vassouraDireita.rect.width / vassouraDireita.rect.height);

        cursorRetangulo.sizeDelta = new Vector2(altura * razao, altura);
        cursorImagem = objeto.GetComponent<Image>();
        cursorImagem.sprite = vassouraCentro;
        cursorImagem.preserveAspect = true;
        cursorImagem.raycastTarget = false;
        cursorRetangulo.SetAsLastSibling();
        objeto.SetActive(false);
    }

    private void AtualizarVassouraEEsfregadas()
    {
        if (cursorRetangulo == null || canvasPaiRetangulo == null)
            return;

        Vector2 pontoTela = Input.mousePosition;
        bool dentroCanvas = RectTransformUtility.RectangleContainsScreenPoint(
            canvasPaiRetangulo, pontoTela, cameraUI
        );

        if (!dentroCanvas)
        {
            cursorRetangulo.gameObject.SetActive(false);
            mouseDentroAnterior = false;
            arrastando = false;
            LimparGestoAtual();
            MostrarCursorNormal();
            return;
        }

        Vector2 posicaoCanvas;
        Vector2 posicaoMouseArea;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasPaiRetangulo, pontoTela, cameraUI, out posicaoCanvas) ||
            !RectTransformUtility.ScreenPointToLocalPointInRectangle(
                area, pontoTela, cameraUI, out posicaoMouseArea))
            return;

        float largura = cursorRetangulo.rect.width;
        float altura = cursorRetangulo.rect.height;
        float deslocamentoCerdas = altura * 0.38f;
        Vector2 destino = posicaoCanvas + Vector2.up * deslocamentoCerdas;

        Vector3 centroAreaMundo = area.TransformPoint(area.rect.center);
        Vector3 centroAreaCanvas = canvasPaiRetangulo.InverseTransformPoint(centroAreaMundo);
        float metadeLarguraArea = area.rect.width * area.lossyScale.x / canvasPaiRetangulo.lossyScale.x * 0.5f;
        float metadeAlturaArea = area.rect.height * area.lossyScale.y / canvasPaiRetangulo.lossyScale.y * 0.5f;

        float xMin = Mathf.Max(
            canvasPaiRetangulo.rect.xMin + largura * 0.5f,
            centroAreaCanvas.x - metadeLarguraArea - margemHorizontalVassoura
        );
        float xMax = Mathf.Min(
            canvasPaiRetangulo.rect.xMax - largura * 0.5f,
            centroAreaCanvas.x + metadeLarguraArea + margemHorizontalVassoura
        );
        float yMin = Mathf.Max(
            canvasPaiRetangulo.rect.yMin + altura * 0.5f,
            centroAreaCanvas.y - metadeAlturaArea - margemVerticalVassoura
        );
        float yMax = Mathf.Min(
            canvasPaiRetangulo.rect.yMax - altura * 0.5f,
            centroAreaCanvas.y + metadeAlturaArea + margemVerticalVassoura
        );

        destino.x = Mathf.Clamp(destino.x, xMin, xMax);
        destino.y = Mathf.Clamp(destino.y, yMin, yMax);

        if (!mouseDentroAnterior || !cursorRetangulo.gameObject.activeSelf)
        {
            cursorRetangulo.anchoredPosition = destino;
            velocidadeSuavizacao = Vector2.zero;
            movimentoAcumuladoAnimacao = 0f;
            tempoAmostraAnimacao = 0f;
            posicaoAnteriorAnimacaoMouse = posicaoMouseArea;
            posicaoAnteriorMouse = posicaoMouseArea;
        }
        else
        {
            cursorRetangulo.anchoredPosition = Vector2.SmoothDamp(
                cursorRetangulo.anchoredPosition,
                destino,
                ref velocidadeSuavizacao,
                tempoSuavizacaoVassoura
            );

            if (Vector2.Distance(cursorRetangulo.anchoredPosition, destino) < 0.5f)
            {
                cursorRetangulo.anchoredPosition = destino;
                velocidadeSuavizacao = Vector2.zero;
            }
        }

        cursorRetangulo.gameObject.SetActive(true);
        EsconderCursorNormal();

        float deslocamentoXAnimacao = posicaoMouseArea.x - posicaoAnteriorAnimacaoMouse.x;
        posicaoAnteriorAnimacaoMouse = posicaoMouseArea;
        movimentoAcumuladoAnimacao += deslocamentoXAnimacao;
        tempoAmostraAnimacao += Time.unscaledDeltaTime;

        if (tempoAmostraAnimacao >= 0.12f)
        {
            if (movimentoAcumuladoAnimacao >= movimentoMinimoAnimacao && vassouraDireita != null)
                cursorImagem.sprite = vassouraDireita;
            else if (movimentoAcumuladoAnimacao <= -movimentoMinimoAnimacao && vassouraEsquerda != null)
                cursorImagem.sprite = vassouraEsquerda;
            else
                cursorImagem.sprite = vassouraCentro;

            movimentoAcumuladoAnimacao = 0f;
            tempoAmostraAnimacao = 0f;
        }

        mouseDentroAnterior = true;

        Vector3 cerdasMundo = cursorRetangulo.TransformPoint(new Vector3(0f, -deslocamentoCerdas, 0f));
        Vector3 cerdasAreaMundo = area.InverseTransformPoint(cerdasMundo);
        Vector2 pontoCerdasArea = new Vector2(cerdasAreaMundo.x, cerdasAreaMundo.y);

        if (Input.GetMouseButtonDown(0))
        {
            arrastando = true;
            posicaoAnteriorMouse = posicaoMouseArea;
            LimparGestoAtual();
            return;
        }

        if (!Input.GetMouseButton(0))
        {
            arrastando = false;
            LimparGestoAtual();
            return;
        }

        if (!arrastando)
        {
            arrastando = true;
            posicaoAnteriorMouse = posicaoMouseArea;
            LimparGestoAtual();
            return;
        }

        Vector2 posicaoAnterior = posicaoAnteriorMouse;
        Vector2 movimentoMouse = posicaoMouseArea - posicaoAnterior;
        posicaoAnteriorMouse = posicaoMouseArea;

        if (movimentoMouse.magnitude < 1.5f)
            return;

        SujeiraAtiva sujeiraAtingida = EncontrarSujeiraSobCerdas(
            posicaoAnterior, posicaoMouseArea, pontoCerdasArea
        );

        if (sujeiraAtingida == null)
        {
            LimparGestoAtual();
            return;
        }

        if (alvoEmLimpeza != sujeiraAtingida)
        {
            LimparGestoAtual();
            alvoEmLimpeza = sujeiraAtingida;
        }

        varrendoSujeiraNesteFrame = true;

        if (deslocamentoEsfregada.sqrMagnitude > 1f &&
            Vector2.Dot(deslocamentoEsfregada.normalized, movimentoMouse.normalized) < -0.35f)
        {
            deslocamentoEsfregada = Vector2.zero;
        }

        deslocamentoEsfregada += movimentoMouse;

        if (deslocamentoEsfregada.magnitude < distanciaMinimaEsfregada)
            return;

        Vector2 direcaoAtual = deslocamentoEsfregada.normalized;
        deslocamentoEsfregada = Vector2.zero;

        if (sujeiraAtingida.ultimaDirecao != Vector2.zero &&
            Vector2.Dot(direcaoAtual, sujeiraAtingida.ultimaDirecao) > 0.25f)
        {
            return;
        }

        sujeiraAtingida.ultimaDirecao = direcaoAtual;
        sujeiraAtingida.esfregadas++;
        AtualizarSpriteDaSujeira(sujeiraAtingida);
    }

    private SujeiraAtiva EncontrarSujeiraSobCerdas(
        Vector2 mouseAnterior, Vector2 mouseAtual, Vector2 cerdasAtuais)
    {
        SujeiraAtiva melhor = null;
        float menorDistancia = float.MaxValue;

        foreach (SujeiraAtiva sujeira in sujeiras)
        {
            if (sujeira.retangulo == null)
                continue;

            Vector2 centro = sujeira.retangulo.anchoredPosition;
            float distancia = Mathf.Min(
                DistanciaPontoAoSegmento(centro, mouseAnterior, mouseAtual),
                Vector2.Distance(centro, cerdasAtuais)
            );

            float alcance = sujeira.retangulo.rect.width * 0.5f +
                            Mathf.Min(12f, cursorRetangulo.rect.width * 0.18f);

            if (distancia <= alcance && distancia < menorDistancia)
            {
                melhor = sujeira;
                menorDistancia = distancia;
            }
        }

        return melhor;
    }

    private static float DistanciaPontoAoSegmento(Vector2 ponto, Vector2 inicio, Vector2 fim)
    {
        Vector2 segmento = fim - inicio;
        float comprimentoQuadrado = segmento.sqrMagnitude;

        if (comprimentoQuadrado < 0.001f)
            return Vector2.Distance(ponto, fim);

        float proporcao = Mathf.Clamp01(
            Vector2.Dot(ponto - inicio, segmento) / comprimentoQuadrado
        );

        return Vector2.Distance(ponto, inicio + segmento * proporcao);
    }

    private void AtualizarSpriteDaSujeira(SujeiraAtiva sujeira)
    {
        if (sujeira.esfregadas < sujeira.resistencia)
        {
            int etapa = Mathf.Min(
                sujeira.esfregadas,
                sujeira.etapas.Length - 1
            );

            if (sujeira.etapas[etapa] != null)
                sujeira.imagem.sprite = sujeira.etapas[etapa];
            else
            {
                Color cor = sujeira.imagem.color;

                cor.a = 1f - (float)sujeira.esfregadas /
                    sujeira.resistencia;

                sujeira.imagem.color = cor;
            }

            return;
        }

        progressoGanho = Mathf.Min(
            100f,
            progressoGanho + sujeira.pontos
        );

        if (progressoBarra != null)
            progressoBarra.AdicionarProgresso(sujeira.pontos);
        else
            Debug.LogWarning(
                "VarrerCasa: associe Progresso Barra no Inspector."
            );

        if (alvoEmLimpeza == sujeira)
            LimparGestoAtual();

        sujeiras.Remove(sujeira);
        Destroy(sujeira.retangulo.gameObject);

        if (progressoGanho >= 100f)
        {
            jogando = false;

            // Interrompe o som da vassoura
            DefinirSomVarrendo(false);

            bool registrado =
                CooldownMinigames.TentarRegistrarVitoria(
                    TipoMinigame.VarrerCasa,
                    minutosCooldown
                );

            if (!registrado)
            {
                Debug.LogWarning(
                    "[VARRER] Nao foi possivel registrar o cooldown."
                );
            }

            if (movimentoChao != null)
                movimentoChao.enabled = false;

            RemoverSujeiras();

            if (cursorRetangulo != null)
                cursorRetangulo.gameObject.SetActive(false);

            MostrarCursorNormal();

            if (painelVitoria != null)
            {
                // Abre o painel de vitoria
                painelVitoria.SetActive(true);

                // Reproduz o som de vitoria uma unica vez
                if (audioSource != null && somGanhou != null)
                {
                    audioSource.loop = false;
                    audioSource.PlayOneShot(somGanhou);
                }
            }
            else
            {
                Debug.LogWarning(
                    "VarrerCasa: configure Painel Vitoria no Inspector."
                );
            }

            Debug.Log(
                "VarrerCasa: limpeza concluida com 100%."
            );
        }
    }


    private void LimparGestoAtual()
    {
        alvoEmLimpeza = null;
        deslocamentoEsfregada = Vector2.zero;
    }

    private void RemoverSujeiras()
    {
        foreach (SujeiraAtiva sujeira in sujeiras)
        {
            if (sujeira.retangulo != null)
                Destroy(sujeira.retangulo.gameObject);
        }

        sujeiras.Clear();
        LimparGestoAtual();
    }

    private void DestruirCursor()
    {
        if (cursorRetangulo != null)
        {
            cursorRetangulo.gameObject.SetActive(false);
            Destroy(cursorRetangulo.gameObject);
        }

        cursorRetangulo = null;
        cursorImagem = null;
    }

    private void EsconderCursorNormal()
    {
        Cursor.visible = false;

        if (cursorPersonalizadoDoJogo != null && cursorPersonalizadoDoJogo.activeSelf)
            cursorPersonalizadoDoJogo.SetActive(false);
    }

    private void MostrarCursorNormal()
    {
        if (cursorPersonalizadoDoJogo != null && cursorPersonalizadoEstavaAtivo)
        {
            if (!cursorPersonalizadoDoJogo.activeSelf)
                cursorPersonalizadoDoJogo.SetActive(true);

            Cursor.visible = false;
        }
        else
        {
            Cursor.visible = true;
        }
    }

    private void RestaurarCursorAoFechar()
    {
        if (!estadoOriginalRegistrado || !Application.isPlaying)
            return;

        if (cursorPersonalizadoDoJogo != null &&
            cursorPersonalizadoDoJogo.activeSelf != cursorPersonalizadoEstavaAtivo)
        {
            cursorPersonalizadoDoJogo.SetActive(cursorPersonalizadoEstavaAtivo);
        }

        Cursor.visible = visibilidadeCursorSistemaOriginal;
        estadoOriginalRegistrado = false;
    }

    private void DefinirSomVarrendo(bool tocar)
    {
        if (audioSource == null)
            return;

        if (!tocar || somVarrendo == null)
        {
            if (audioSource.isPlaying)
                audioSource.Stop();

            return;
        }

        if (!audioSource.isPlaying)
        {
            audioSource.clip = somVarrendo;
            audioSource.loop = true;
            audioSource.Play();
        }
    }
}