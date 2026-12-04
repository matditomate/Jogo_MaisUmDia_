using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FadeManager : MonoBehaviour
{
    public static FadeManager instance;

    private const float DuracaoPadrao = 0.45f;

    [SerializeField] private CanvasGroup fadeCanvasGroup;

    private readonly Queue<string> cenasPendentes = new Queue<string>();
    private string cenaEmTransicao;

    public bool Ocupado { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void GarantirInstancia()
    {
        ObterInstancia();
    }

    private static FadeManager ObterInstancia()
    {
        if (instance == null)
            new GameObject("FadeManager").AddComponent<FadeManager>();

        return instance;
    }

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        PrepararCanvas();
    }

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }

    private void PrepararCanvas()
    {
        if (fadeCanvasGroup == null)
        {
            GameObject canvasObjeto = new GameObject("CanvasTransicao",
                typeof(RectTransform), typeof(Canvas), typeof(CanvasGroup), typeof(GraphicRaycaster));
            canvasObjeto.transform.SetParent(transform, false);
            fadeCanvasGroup = canvasObjeto.GetComponent<CanvasGroup>();

            GameObject painel = new GameObject("PainelPreto", typeof(RectTransform), typeof(Image));
            painel.transform.SetParent(canvasObjeto.transform, false);
            Image imagem = painel.GetComponent<Image>();
            imagem.color = Color.black;
            imagem.raycastTarget = true;

            RectTransform rect = (RectTransform)painel.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        Canvas canvas = fadeCanvasGroup.GetComponentInParent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.overrideSorting = true;
        canvas.sortingOrder = short.MaxValue;
        canvas.transform.localScale = Vector3.one;
        if (canvas.GetComponent<GraphicRaycaster>() == null)
            canvas.gameObject.AddComponent<GraphicRaycaster>();

        foreach (Image imagem in fadeCanvasGroup.GetComponentsInChildren<Image>(true))
            imagem.raycastTarget = true;

        canvas.gameObject.SetActive(true);
        fadeCanvasGroup.gameObject.SetActive(true);
        fadeCanvasGroup.alpha = 0f;
        fadeCanvasGroup.interactable = false;
        fadeCanvasGroup.blocksRaycasts = false;
    }

    public static void TrocarCena(string nomeCena, float duracao = DuracaoPadrao)
    {
        ObterInstancia().IrParaCena(nomeCena, duracao);
    }

    public static void TrocarCenaComTelaCoberta(string nomeCena, float duracao = DuracaoPadrao)
    {
        ObterInstancia().SolicitarTransicao(nomeCena, duracao, true);
    }

    public void IrParaCena(string nomeCena, float duracao = DuracaoPadrao)
    {
        SolicitarTransicao(nomeCena, duracao, false);
    }

    private void SolicitarTransicao(string nomeCena, float duracao, bool telaCoberta)
    {
        if (string.IsNullOrEmpty(nomeCena) || !Application.CanStreamedLevelBeLoaded(nomeCena))
        {
            Debug.LogError("Cena de destino inválida para a transição: " + nomeCena, this);
            return;
        }

        if (Ocupado && (cenaEmTransicao == nomeCena || cenasPendentes.Contains(nomeCena)))
            return;

        cenasPendentes.Enqueue(nomeCena);
        if (Ocupado)
            return;

        Ocupado = true;
        if (telaCoberta)
            fadeCanvasGroup.alpha = 1f;

        StartCoroutine(RotinaTransicao(Mathf.Max(0f, duracao)));
    }

    // Fade reutilizável para qualquer CanvasGroup (ex.: TutorialControles)
    public IEnumerator FadeEmAlvo(CanvasGroup alvo, float de, float para, float duracao)
    {
        if (alvo == null) yield break;

        if (para > 0f)
            alvo.blocksRaycasts = true;

        alvo.alpha = de;
        float tempo = 0f;
        while (tempo < duracao)
        {
            tempo += Time.unscaledDeltaTime;
            alvo.alpha = Mathf.Lerp(de, para, Mathf.SmoothStep(0f, 1f, tempo / duracao));
            yield return null;
        }

        alvo.alpha = para;
        alvo.blocksRaycasts = para > 0f;
    }

    private IEnumerator RotinaTransicao(float duracao)
    {
        fadeCanvasGroup.blocksRaycasts = true;
        try
        {
            do
            {
                if (fadeCanvasGroup.alpha < 1f)
                    yield return Fade(fadeCanvasGroup.alpha, 1f, duracao);

                // O Start da estação pode pedir a casa imediatamente. Mantém a tela
                // coberta até chegar à cena que realmente vai aparecer ao jogador.
                while (cenasPendentes.Count > 0)
                {
                    cenaEmTransicao = cenasPendentes.Dequeue();
                    yield return SceneManager.LoadSceneAsync(cenaEmTransicao);

                    // Aguarda o posicionamento e os diálogos da cena carregada.
                    yield return null;
                    yield return new WaitForSecondsRealtime(0.1f);
                }

                yield return Fade(fadeCanvasGroup.alpha, 0f, duracao, true);
            }
            while (cenasPendentes.Count > 0);
        }
        finally
        {
            fadeCanvasGroup.alpha = 0f;
            fadeCanvasGroup.blocksRaycasts = false;
            cenasPendentes.Clear();
            cenaEmTransicao = null;
            Ocupado = false;
        }
    }

    private IEnumerator Fade(float de, float para, float duracao, bool interromperSeNovaCena = false)
    {
        if (fadeCanvasGroup == null) yield break;

        float tempo = 0f;
        while (tempo < duracao)
        {
            if (interromperSeNovaCena && cenasPendentes.Count > 0)
                yield break;

            tempo += Time.unscaledDeltaTime;
            fadeCanvasGroup.alpha = Mathf.Lerp(de, para, Mathf.SmoothStep(0f, 1f, tempo / duracao));
            yield return null;
        }
        fadeCanvasGroup.alpha = para;
    }
}
