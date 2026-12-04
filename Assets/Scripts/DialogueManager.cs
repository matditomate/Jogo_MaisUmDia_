using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Ink.Runtime;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    public event Action<string> OnDialogueFinished;

    private enum PanelType
    {
        Dialogue,
        Thought
    }

    [System.Serializable]
    public class SpeakerPortrait
    {
        public string speakerName;
        public Sprite portrait;
    }

    [Header("Canvas do Diálogo")]
    [SerializeField] private Canvas canvasDialogoCanvas;

    private CanvasGroup canvasDialogoGroup;
    private GraphicRaycaster canvasDialogoRaycaster;

    [Header("Sort Order do Canvas")]
    [SerializeField] private int sortOrderNaFrente = 1000;
    [SerializeField] private int sortOrderAtras = -100;

    [Header("Ink")]
    [SerializeField] private TextAsset inkJson;

    [Header("Resultado do Ink")]
    [SerializeField] private string resultVariableName = "resultado_dialogo";

    [Header("Painel Diálogo")]
    [SerializeField] private GameObject painelDialogo;
    [SerializeField] private TMP_Text textoFala;
    [SerializeField] private TMP_Text textoNome;
    [SerializeField] private Image personagemPortrait;

    [Header("Painel Pensamento")]
    [SerializeField] private GameObject painelPensamento;
    [SerializeField] private TMP_Text textoPensamento;

    [Header("Painel Escolha")]
    [SerializeField] private GameObject painelEscolha;
    [SerializeField] private TMP_Text textoPergunta;
    [SerializeField] private Button botaoEscolhaModelo;
    [SerializeField] private RectTransform conteudoEscolhas;

    private readonly List<Button> botoesEscolha = new List<Button>();
    private Vector2 tamanhoCanvasEscolhas;

    [Header("Portraits")]
    [SerializeField] private SpeakerPortrait[] speakerPortraits;

    [Header("Typing")]
    [SerializeField] private float typingSpeed = 0.03f;

    private Story story;

    private bool dialogueActive;
    private bool isTyping;

    private string currentLine;

    private Coroutine typingCoroutine;

    private PanelType currentPanel = PanelType.Dialogue;
    private PanelType previousPanel = PanelType.Dialogue;

    private Action<string> onDialogueFinished;
    private Action<string> onChoiceSelected;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        PrepararCanvasDialogo();

        if (botaoEscolhaModelo != null)
            botaoEscolhaModelo.gameObject.SetActive(false);

        if (inkJson != null)
            story = new Story(inkJson.text);
        else
            Debug.LogError("Ink Json não foi colocado no DialogueManager.");

        HideAllPanels();
        EsconderCanvasDialogo();
    }

    private void PrepararCanvasDialogo()
    {
        if (canvasDialogoCanvas == null)
        {
            canvasDialogoCanvas = GetComponentInChildren<Canvas>(true);
        }

        if (canvasDialogoCanvas == null)
        {
            Debug.LogError("Nenhum Canvas foi encontrado dentro do prefab do DialogueManager.");
            return;
        }

        canvasDialogoCanvas.overrideSorting = true;

        canvasDialogoGroup = canvasDialogoCanvas.GetComponent<CanvasGroup>();
        canvasDialogoRaycaster = canvasDialogoCanvas.GetComponent<GraphicRaycaster>();

        Debug.Log("Canvas do diálogo encontrado: " + GetPath(canvasDialogoCanvas.transform));
    }

    private string GetPath(Transform obj)
    {
        string path = obj.name;

        while (obj.parent != null)
        {
            obj = obj.parent;
            path = obj.name + "/" + path;
        }

        return path;
    }

    public void ColocarDialogoNaFrente()
    {
        if (canvasDialogoCanvas == null)
            return;

        canvasDialogoCanvas.overrideSorting = true;
        canvasDialogoCanvas.sortingOrder = sortOrderNaFrente;

        Debug.Log("Diálogo na frente. Sort Order: " + canvasDialogoCanvas.sortingOrder);
    }

    public void ColocarDialogoAtras()
    {
        if (canvasDialogoCanvas == null)
            return;

        canvasDialogoCanvas.overrideSorting = true;
        canvasDialogoCanvas.sortingOrder = sortOrderAtras;

        Debug.Log("Diálogo atrás. Sort Order: " + canvasDialogoCanvas.sortingOrder);
    }

    private void MostrarCanvasDialogo()
    {
        if (canvasDialogoCanvas == null)
            return;

        canvasDialogoCanvas.gameObject.SetActive(true);

        ColocarDialogoNaFrente();

        if (canvasDialogoGroup != null)
        {
            canvasDialogoGroup.alpha = 1f;
            canvasDialogoGroup.interactable = true;
            canvasDialogoGroup.blocksRaycasts = true;
        }

        if (canvasDialogoRaycaster != null)
            canvasDialogoRaycaster.enabled = true;
    }

    private void EsconderCanvasDialogo()
    {
        if (canvasDialogoCanvas == null)
            return;

        ColocarDialogoAtras();

        if (canvasDialogoGroup != null)
        {
            canvasDialogoGroup.alpha = 0f;
            canvasDialogoGroup.interactable = false;
            canvasDialogoGroup.blocksRaycasts = false;
        }

        if (canvasDialogoRaycaster != null)
            canvasDialogoRaycaster.enabled = false;

        canvasDialogoCanvas.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (!dialogueActive || (FadeManager.instance != null && FadeManager.instance.Ocupado))
            return;

        if (painelEscolha != null && painelEscolha.activeSelf)
            return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isTyping)
                FinishTyping();
            else
                ContinueStory();
        }
    }

    private void LateUpdate()
    {
        if (painelEscolha == null || !painelEscolha.activeInHierarchy ||
            canvasDialogoCanvas == null || conteudoEscolhas == null ||
            story == null || story.currentChoices.Count == 0)
            return;

        Vector2 tamanhoAtual = ((RectTransform)canvasDialogoCanvas.transform).rect.size;
        if (tamanhoAtual != tamanhoCanvasEscolhas)
            OrganizarEscolhas();
    }

    public void StartDialogue(string knot, Action<string> callback = null, Action<string> choiceCallback = null)
    {
        if (inkJson == null)
        {
            Debug.LogError("Ink Json não foi colocado no DialogueManager.");
            return;
        }

        if (story == null)
            story = new Story(inkJson.text);

        story.ResetState();

        try
        {
            story.ChoosePathString(knot);
        }
        catch
        {
            Debug.LogError($"Knot '{knot}' não encontrado no Ink.");
            return;
        }

        onDialogueFinished = callback;
        onChoiceSelected = choiceCallback;
        dialogueActive = true;
        currentPanel = PanelType.Dialogue;
        previousPanel = PanelType.Dialogue;

        MostrarCanvasDialogo();

        ContinueStory();
    }

    private void ContinueStory()
    {
        if (!story.canContinue)
        {
            if (story.currentChoices.Count > 0)
            {
                DisplayChoices();
                return;
            }

            EndDialogue();
            return;
        }

        currentLine = story.Continue().Trim();

        ReadTags();
        ShowCurrentPanel();

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeText(currentLine));
    }

    private IEnumerator TypeText(string text)
    {
        isTyping = true;

        TMP_Text currentText = GetCurrentText();

        if (currentText != null)
            currentText.text = "";

        while (FadeManager.instance != null && FadeManager.instance.Ocupado)
            yield return null;

        foreach (char letter in text)
        {
            if (currentText != null)
                currentText.text += letter;

            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
        typingCoroutine = null;
    }

    private void FinishTyping()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        TMP_Text currentText = GetCurrentText();

        if (currentText != null)
            currentText.text = currentLine;

        isTyping = false;
    }

    private TMP_Text GetCurrentText()
    {
        if (currentPanel == PanelType.Thought)
            return textoPensamento;

        return textoFala;
    }

    private void DisplayChoices()
    {
        previousPanel = currentPanel;

        HideAllPanels();

        if (painelEscolha != null)
            painelEscolha.SetActive(true);

        if (textoPergunta != null)
            textoPergunta.text = currentLine;

        if (botaoEscolhaModelo == null || conteudoEscolhas == null)
        {
            Debug.LogError("Modelo ou conteúdo das escolhas não foi configurado no DialogueManager.");
            return;
        }

        while (botoesEscolha.Count < story.currentChoices.Count)
        {
            Button botao = Instantiate(botaoEscolhaModelo, conteudoEscolhas);
            botao.name = "OpcaoDialogo_" + botoesEscolha.Count;
            botoesEscolha.Add(botao);
        }

        for (int i = 0; i < botoesEscolha.Count; i++)
        {
            Button botao = botoesEscolha[i];
            botao.onClick.RemoveAllListeners();

            bool temEscolha = i < story.currentChoices.Count;
            botao.gameObject.SetActive(temEscolha);

            if (temEscolha)
                ConfigurarBotaoEscolha(botao, story.currentChoices[i]);
        }

        OrganizarEscolhas();
    }

    private void OrganizarEscolhas()
    {
        const float espacamento = 6f;
        const float intervaloPergunta = 12f;
        const float alturaMinimaBotao = 36f;
        const float larguraMinimaColuna = 140f;

        // A moldura ocupa a faixa inferior do sprite de 1006 x 490.
        const float topoMoldura = 140f / 490f;
        const float margemInferior = 25f / 490f;
        const float alturaAreaTexto = 95f / 490f;

        Canvas.ForceUpdateCanvases();

        float largura = conteudoEscolhas.rect.width;
        RectTransform canvasRect = (RectTransform)canvasDialogoCanvas.transform;
        tamanhoCanvasEscolhas = canvasRect.rect.size;
        float alturaMaximaTexto = (canvasRect.rect.height - 20f) / topoMoldura * alturaAreaTexto;
        float alturaPergunta = textoPergunta != null
            ? textoPergunta.GetPreferredValues(currentLine, largura, Mathf.Infinity).y
            : 0f;
        float alturaDisponivel = Mathf.Max(alturaMinimaBotao,
            alturaMaximaTexto - alturaPergunta - intervaloPergunta);

        int quantidade = story.currentChoices.Count;
        int colunas = 1;
        float alturaBotao = alturaMinimaBotao;
        float alturaConteudo = Mathf.Infinity;
        int maximoColunas = Mathf.Min(quantidade,
            Mathf.Max(1, Mathf.FloorToInt((largura + espacamento) / (larguraMinimaColuna + espacamento))));

        for (int candidato = 1; candidato <= maximoColunas; candidato++)
        {
            float larguraBotao = (largura - espacamento * (candidato - 1)) / candidato;
            float alturaCandidata = alturaMinimaBotao;

            for (int i = 0; i < quantidade; i++)
            {
                TMP_Text texto = botoesEscolha[i].GetComponentInChildren<TMP_Text>(true);
                if (texto != null)
                    alturaCandidata = Mathf.Max(alturaCandidata,
                        texto.GetPreferredValues(texto.text, larguraBotao - 42f, Mathf.Infinity).y + 12f);
            }

            int linhas = Mathf.CeilToInt((float)quantidade / candidato);
            float alturaTotal = linhas * alturaCandidata + (linhas - 1) * espacamento;
            if (alturaTotal < alturaConteudo)
            {
                colunas = candidato;
                alturaBotao = alturaCandidata;
                alturaConteudo = alturaTotal;
            }

            if (alturaTotal <= alturaDisponivel)
                break;
        }

        // Listas maiores também ficam inteiras na tela, sem rolagem.
        float escala = Mathf.Min(1f, alturaDisponivel / alturaConteudo);
        float alturaVisivel = alturaConteudo * escala;
        float alturaPainel = Mathf.Max(490f,
            (alturaPergunta + intervaloPergunta + alturaVisivel) / alturaAreaTexto);
        RectTransform painelRect = (RectTransform)painelEscolha.transform;
        painelRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, alturaPainel);

        float baseConteudo = alturaPainel * margemInferior;
        conteudoEscolhas.pivot = new Vector2(0.5f, 1f);
        conteudoEscolhas.localScale = Vector3.one * escala;
        conteudoEscolhas.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, alturaConteudo);
        conteudoEscolhas.anchoredPosition = new Vector2(0f, baseConteudo + alturaVisivel);

        if (textoPergunta != null)
        {
            RectTransform perguntaRect = textoPergunta.rectTransform;
            perguntaRect.pivot = new Vector2(0.5f, 0f);
            perguntaRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, alturaPergunta);
            perguntaRect.anchoredPosition = new Vector2(0f, baseConteudo + alturaVisivel + intervaloPergunta);
        }

        float larguraColuna = (largura - espacamento * (colunas - 1)) / colunas;
        for (int i = 0; i < quantidade; i++)
        {
            RectTransform botaoRect = (RectTransform)botoesEscolha[i].transform;
            botaoRect.anchorMin = botaoRect.anchorMax = new Vector2(0.5f, 1f);
            botaoRect.pivot = new Vector2(0.5f, 1f);
            botaoRect.sizeDelta = new Vector2(larguraColuna, alturaBotao);
            botaoRect.anchoredPosition = new Vector2(
                -largura / 2f + larguraColuna / 2f + (i % colunas) * (larguraColuna + espacamento),
                -(i / colunas) * (alturaBotao + espacamento));
        }
    }

    private void ConfigurarBotaoEscolha(Button botao, Choice escolha)
    {
        TMP_Text textoDoBotao = botao.GetComponentInChildren<TMP_Text>(true);

        if (textoDoBotao != null)
        {
            textoDoBotao.text = escolha.text;
        }
        else
        {
            Debug.LogWarning("Nenhum TMP_Text encontrado dentro do botão: " + botao.name);
        }

        int choiceIndex = escolha.index;
        botao.onClick.AddListener(() =>
        {
            EscolherOpcao(choiceIndex);
        });
    }

    private void EscolherOpcao(int choiceIndex)
    {
        if (FadeManager.instance != null && FadeManager.instance.Ocupado)
            return;

        story.ChooseChoiceIndex(choiceIndex);

        if (painelEscolha != null)
            painelEscolha.SetActive(false);

        currentPanel = previousPanel;

        var escolha = onChoiceSelected;
        ContinueStory();
        if (escolha != null)
            escolha(GetDialogueResult());
    }

    private void ReadTags()
    {
        foreach (string tag in story.currentTags)
        {
            string[] parts = tag.Split(':');

            if (parts.Length < 2)
                continue;

            string key = parts[0].Trim().ToLower();
            string value = parts[1].Trim();

            switch (key)
            {
                case "speaker":
                    SetSpeaker(value);
                    break;

                case "panel":
                    SetPanelByTag(value);
                    break;
            }
        }
    }

    private void SetPanelByTag(string panelName)
    {
        panelName = panelName.ToLower();

        if (panelName == "dialogue" || panelName == "dialogo")
        {
            currentPanel = PanelType.Dialogue;
        }
        else if (panelName == "thought" || panelName == "pensamento")
        {
            currentPanel = PanelType.Thought;
        }
    }

    private string GetNomeVisivel(string speakerName)
    {
        if (string.IsNullOrEmpty(speakerName))
            return "";

        for (int i = 1; i < speakerName.Length; i++)
        {
            if (char.IsUpper(speakerName[i]))
            {
                speakerName = speakerName.Substring(0, i);
                break;
            }
        }

        return speakerName == "Mae" ? "Mãe" : speakerName;
    }

    private void SetSpeaker(string speakerName)
    {
        if (textoNome != null)
            textoNome.text = GetNomeVisivel(speakerName);

        if (personagemPortrait == null)
            return;

        foreach (SpeakerPortrait speakerPortrait in speakerPortraits)
        {
            if (speakerPortrait.speakerName == speakerName)
            {
                personagemPortrait.sprite = speakerPortrait.portrait;
                personagemPortrait.enabled = speakerPortrait.portrait != null;
                return;
            }
        }

        personagemPortrait.sprite = null;
        personagemPortrait.enabled = false;
    }

    private void ShowCurrentPanel()
    {
        HideAllPanels();

        if (currentPanel == PanelType.Dialogue)
        {
            if (painelDialogo != null)
                painelDialogo.SetActive(true);
        }
        else
        {
            if (painelPensamento != null)
                painelPensamento.SetActive(true);
        }
    }

    private void HideAllPanels()
    {
        if (painelDialogo != null)
            painelDialogo.SetActive(false);

        if (painelPensamento != null)
            painelPensamento.SetActive(false);

        if (painelEscolha != null)
            painelEscolha.SetActive(false);
    }

    private string GetDialogueResult()
    {
        if (story == null)
            return "";

        try
        {
            object value = story.variablesState[resultVariableName];

            if (value != null)
                return value.ToString();
        }
        catch
        {
            Debug.LogWarning(
                $"Variável '{resultVariableName}' não encontrada no Ink. " +
                $"Crie no Ink: VAR {resultVariableName} = \"\""
            );
        }

        return "";
    }

    private void EndDialogue()
    {
        dialogueActive = false;
        HideAllPanels();

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        isTyping = false;

        if (textoFala != null)
            textoFala.text = "";

        if (textoPensamento != null)
            textoPensamento.text = "";

        if (textoPergunta != null)
            textoPergunta.text = "";

        string resultado = GetDialogueResult();

        Action<string> callback = onDialogueFinished;
        onDialogueFinished = null;
        onChoiceSelected = null;

        // Esconde o diálogo antigo ANTES de chamar o callback.
        // Assim, se o callback iniciar outro diálogo, ele não será escondido depois.
        EsconderCanvasDialogo();

        callback?.Invoke(resultado);

        OnDialogueFinished?.Invoke(resultado);
    }

    public bool IsDialogueActive()
    {
        return dialogueActive;
    }

    public void CloseDialogue()
    {
        EndDialogue();
    }
}
