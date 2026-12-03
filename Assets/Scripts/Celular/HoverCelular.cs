
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class HoverCelular : MonoBehaviour
{
    private RectTransform rt;
    public Celular scriptCel;
    public bool celUsando = false;

    [SerializeField] private GameObject background;
    [SerializeField] private GameObject bloqueioCelular;

    [Header("Abertura automática do bloco de notas")]
    [SerializeField] private EventTrigger iconeBlocoDeNotas;
    [SerializeField] private RectTransform painelBlocoDeNotas;
    [SerializeField, Min(0.01f)] private float duracaoAbrirCelular = 0.55f;
    [SerializeField, Min(0f)] private float pausaEntreAcoes = 0.35f;
    [SerializeField, Min(0.01f)] private float duracaoAbrirApp = 0.28f;

    public bool AbrindoAutomaticamente { get; private set; }

    private void Awake()
    {
        rt = GetComponent<RectTransform>();
    }

    void Start()
    {
        if (celUsando)
            return;

        rt.anchoredPosition = new Vector3(308.2f, -391f, 0f);
        scriptCel.DesligarTela();
    }

    public void OnHoverEnterEffect()
    {
        if (celUsando ||
            BloqueioInteracoesMinigame.HaMinigameAberto ||
            CameraPanLateral.minigameAtivo)
        {
            return;
        }

        rt.anchoredPosition = new Vector2(308.2f, -343.6f);
        scriptCel.LigarTela();
    }

    public void OnHoverExitEffect()
    {
        if (celUsando || AbrindoAutomaticamente)
            return;

        rt.anchoredPosition = new Vector3(308.2f, -391f, 0f);
        scriptCel.DesligarTela();
    }

    public void OnPointerClickEffect()
    {
        if (celUsando || AbrindoAutomaticamente)
            return;

        if (!PrepararAbertura())
            return;

        rt.anchoredPosition = new Vector3(0f, -35f, 0f);
    }

    private bool PrepararAbertura()
    {
        if (!celUsando && !BloqueioInteracoesMinigame.TentarAbrir(bloqueioCelular))
            return false;

        celUsando = true;
        scriptCel.LigarTela();
        if (background != null)
            background.SetActive(true);

        return true;
    }

    public void AbrirBlocoDeNotasAutomaticamente(Action aoAbrir = null)
    {
        if (AbrindoAutomaticamente)
            return;

        PrepararReferenciasBlocoDeNotas();

        if (rt == null || scriptCel == null || iconeBlocoDeNotas == null || painelBlocoDeNotas == null)
        {
            Debug.LogError(
                $"Referências da abertura automática do bloco de notas ausentes em '{name}'. " +
                $"Encontrados: RectTransform={rt != null}, Celular={scriptCel != null}, " +
                $"ícone={iconeBlocoDeNotas != null}, painel={painelBlocoDeNotas != null}.", this);
            return;
        }

        if (!PrepararAbertura())
            return;

        StartCoroutine(SequenciaAbrirBlocoDeNotas(aoAbrir));
    }

    private void PrepararReferenciasBlocoDeNotas()
    {
        if (rt == null)
            rt = GetComponent<RectTransform>();
        if (scriptCel == null)
            scriptCel = GetComponent<Celular>();

        if (painelBlocoDeNotas == null)
        {
            var blocoDeNotas = GetComponentInChildren<BlocoDeNotasUI>(true);
            if (blocoDeNotas != null)
                painelBlocoDeNotas = blocoDeNotas.GetComponent<RectTransform>();
        }

        if (iconeBlocoDeNotas != null || painelBlocoDeNotas == null)
            return;

        // A tela inicial e as notas começam desativadas; a busca fica restrita a este celular.
        foreach (var icone in GetComponentsInChildren<EventTrigger>(true))
        {
            // Os botões de início e desligar também referenciam o painel para fechá-lo.
            if (icone.name != "AppBlocoDeNotas")
                continue;

            foreach (var evento in icone.triggers)
            {
                if (evento.eventID != EventTriggerType.PointerClick || evento.callback == null)
                    continue;

                for (int i = 0; i < evento.callback.GetPersistentEventCount(); i++)
                {
                    if (evento.callback.GetPersistentTarget(i) == painelBlocoDeNotas.gameObject &&
                        evento.callback.GetPersistentMethodName(i) == "SetActive")
                    {
                        iconeBlocoDeNotas = icone;
                        return;
                    }
                }
            }
        }
    }

    private IEnumerator SequenciaAbrirBlocoDeNotas(Action aoAbrir)
    {
        AbrindoAutomaticamente = true;

        CanvasGroup grupoCelular = GetComponent<CanvasGroup>();
        if (grupoCelular == null)
            grupoCelular = gameObject.AddComponent<CanvasGroup>();

        CanvasGroup grupoNotas = painelBlocoDeNotas.GetComponent<CanvasGroup>();
        if (grupoNotas == null)
            grupoNotas = painelBlocoDeNotas.gameObject.AddComponent<CanvasGroup>();

        bool interacaoAnterior = grupoCelular.interactable;
        bool raycastsAnteriores = grupoCelular.blocksRaycasts;
        Vector2 posicaoInicial = rt.anchoredPosition;
        Vector3 escalaIcone = iconeBlocoDeNotas.transform.localScale;
        Vector3 escalaNotas = painelBlocoDeNotas.localScale;
        float alphaNotas = grupoNotas.alpha;

        try
        {
            // A navegação automática mantém o cenário e os botões bloqueados até terminar.
            grupoCelular.interactable = false;
            grupoCelular.blocksRaycasts = false;

            yield return Animar(duracaoAbrirCelular, t =>
                rt.anchoredPosition = Vector2.Lerp(posicaoInicial, new Vector2(0f, -35f), t));
            yield return new WaitForSecondsRealtime(pausaEntreAcoes);

            yield return scriptCel.DesbloquearAutomaticamente();
            yield return new WaitForSecondsRealtime(pausaEntreAcoes);

            yield return Animar(0.1f, t =>
                iconeBlocoDeNotas.transform.localScale = Vector3.Lerp(escalaIcone, escalaIcone * 0.88f, t));
            yield return Animar(0.1f, t =>
                iconeBlocoDeNotas.transform.localScale = Vector3.Lerp(escalaIcone * 0.88f, escalaIcone, t));

            grupoNotas.alpha = 0f;
            painelBlocoDeNotas.localScale = escalaNotas * 0.9f;
            // Usa a mesma navegação do toque manual, incluindo o fundo e a tela de aplicativos.
            iconeBlocoDeNotas.OnPointerClick(new PointerEventData(EventSystem.current));

            yield return Animar(duracaoAbrirApp, t =>
            {
                grupoNotas.alpha = Mathf.Lerp(0f, alphaNotas, t);
                painelBlocoDeNotas.localScale = Vector3.Lerp(escalaNotas * 0.9f, escalaNotas, t);
            });
        }
        finally
        {
            if (grupoCelular != null)
            {
                grupoCelular.interactable = interacaoAnterior;
                grupoCelular.blocksRaycasts = raycastsAnteriores;
            }
            if (iconeBlocoDeNotas != null)
                iconeBlocoDeNotas.transform.localScale = escalaIcone;
            if (painelBlocoDeNotas != null)
                painelBlocoDeNotas.localScale = escalaNotas;
            if (grupoNotas != null)
                grupoNotas.alpha = alphaNotas;

            AbrindoAutomaticamente = false;
        }

        if (painelBlocoDeNotas != null && painelBlocoDeNotas.gameObject.activeInHierarchy)
            aoAbrir?.Invoke();
    }

    private static IEnumerator Animar(float duracao, Action<float> atualizar)
    {
        float tempo = 0f;
        atualizar(0f);
        while (tempo < duracao)
        {
            tempo += Time.unscaledDeltaTime;
            atualizar(Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(tempo / duracao)));
            yield return null;
        }
        atualizar(1f);
    }

    public void FecharBloqueioCelular()
    {
        if (bloqueioCelular != null)
        {
            bloqueioCelular.SetActive(false);
        }
    }
}
