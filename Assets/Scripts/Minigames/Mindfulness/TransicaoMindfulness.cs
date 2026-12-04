
using System.Collections;
using UnityEngine;

public class TransicaoMindfulness : MonoBehaviour
{
    [Header("Referencias")]

    [SerializeField]
    private GameObject canvasTutorial;

    [SerializeField]
    private CanvasGroup painelInicial;

    [SerializeField]
    private OndaMindfulnessUI onda;

    [SerializeField]
    private PercursoMindfulnessUI percurso;

    [Header("Configuracoes")]

    [SerializeField, Min(0.1f)]
    private float duracaoTransicao = 2.2f;

    private bool iniciou;
    private bool aguardandoTutorial = false;
    private bool painelInicialLiberado = false;

    private int frameAberturaTutorial;

    private TutorialPanel tutorial;

    
    private void OnEnable()
    {
        if (!Application.isPlaying)
            return;

        if (BloqueioInteracoesMinigame.AnsiedadeEmAndamento)
        {
            gameObject.SetActive(false);
            return;
        }

        iniciou = false;
        aguardandoTutorial = false;
        painelInicialLiberado = false;

        if (painelInicial != null)
        {
            painelInicial.alpha = 0f;
            painelInicial.interactable = false;
            painelInicial.blocksRaycasts = false;
        }

        if (percurso != null)
        {
            percurso.gameObject.SetActive(false);
        }

        if (onda != null)
        {
            onda.gameObject.SetActive(false);
        }
    }

    public void AbrirTutorial()
    {
        if (BloqueioInteracoesMinigame.AnsiedadeEmAndamento)
            return;

        if (!Application.isPlaying ||
            aguardandoTutorial ||
            painelInicialLiberado ||
            iniciou)
            return;

        // Procura o tutorial caso a referência esteja vazia
        if (canvasTutorial == null)
        {
            TutorialPanel[] tutoriais = FindObjectsByType<TutorialPanel>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );

            foreach (TutorialPanel painel in tutoriais)
            {
                if (painel.gameObject.name == "TutorialPanelMindfulness")
                {
                    canvasTutorial = painel.gameObject;
                    break;
                }
            }
        }

        if (canvasTutorial == null)
        {
            Debug.LogError(
                "[MINDFULNESS] Canvas Tutorial nao encontrado!",
                this
            );

            return;
        }

        if (painelInicial == null)
        {
            Debug.LogError(
                "[MINDFULNESS] Painel Inicial nao configurado!",
                this
            );

            return;
        }

        tutorial = canvasTutorial.GetComponent<TutorialPanel>();

        if (tutorial == null)
        {
            Debug.LogError(
                "[MINDFULNESS] TutorialPanel nao encontrado!",
                this
            );

            return;
        }

        if (TutorialPanel.Bloqueando)
            return;

        aguardandoTutorial = true;
        frameAberturaTutorial = Time.frameCount;

        tutorial.aoFinalizar.RemoveListener(
            AoFinalizarTutorial
        );

        tutorial.aoFinalizar.AddListener(
            AoFinalizarTutorial
        );

        Debug.Log(
            "[MINDFULNESS] Abrindo tutorial: " +
            canvasTutorial.name,
            this
        );

        tutorial.Mostrar();
    }

    private void Update()
    {
        if (!aguardandoTutorial)
            return;

        if (!TutorialPanel.Aberto)
            return;

        if (tutorial == null ||
            !canvasTutorial.activeInHierarchy)
            return;

        if (Time.frameCount <= frameAberturaTutorial)
            return;

        if (Input.anyKeyDown &&
            !Input.GetMouseButtonDown(0))
        {
            tutorial.gameObject.SendMessage(
                "Fechar",
                SendMessageOptions.RequireReceiver
            );
        }
    }

    private void AoFinalizarTutorial()
    {
        if (!aguardandoTutorial)
            return;

        aguardandoTutorial = false;

        tutorial.aoFinalizar.RemoveListener(
            AoFinalizarTutorial
        );

        StartCoroutine(AguardarFimTutorial());
    }

    private IEnumerator AguardarFimTutorial()
    {
        yield return null;

        while (TutorialPanel.Bloqueando)
        {
            yield return null;
        }

        AbrirPainelInicial();
    }
    
    private void AbrirPainelInicial()
    {
        Debug.Log(
            "[MINDFULNESS] Tutorial finalizado. Abrindo painel inicial!",
            this
        );

        iniciou = false;

        if (painelInicial != null)
        {
            painelInicial.alpha = 1f;
            painelInicial.interactable = true;
            painelInicial.blocksRaycasts = true;
        }

        if (percurso != null)
        {
            percurso.gameObject.SetActive(false);
        }

        if (onda != null)
        {
            onda.RestaurarVisualInicial();
            onda.gameObject.SetActive(true);
        }

        painelInicialLiberado = true;

        Debug.Log(
            "[MINDFULNESS] Estado do painel inicial:" +
            "\nActive Self: " + painelInicial.gameObject.activeSelf +
            "\nActive In Hierarchy: " + painelInicial.gameObject.activeInHierarchy +
            "\nAlpha: " + painelInicial.alpha,
            this
        );
    }


    public void Iniciar()
    {
        if (BloqueioInteracoesMinigame.AnsiedadeEmAndamento)
            return;

        if (!painelInicialLiberado)
            return;

        if (!RotinaRobin.PodeIniciarMinigame())
        {
            return;
        }

        if (!Application.isPlaying || iniciou)
            return;

        if (!CooldownMinigames.PodeJogar(TipoMinigame.Mindfulness))
        {
            Debug.Log(
                "[MINDFULNESS] Minigame temporariamente indisponivel."
            );

            return;
        }

        if (painelInicial == null ||
            onda == null ||
            percurso == null)
        {
            Debug.LogError(
                "[MINDFULNESS] Referencias incompletas."
            );

            return;
        }

        iniciou = true;

        painelInicial.interactable = false;
        painelInicial.blocksRaycasts = false;

        StartCoroutine(ExecutarTransicao());
    }

    private IEnumerator ExecutarTransicao()
    {
        float tempo = 0f;

        float duracao = Mathf.Max(
            0.1f,
            duracaoTransicao
        );

        Color corDestino =
            percurso.ObterCorVisual(0f);

        while (tempo < duracao)
        {
            tempo += Time.unscaledDeltaTime;

            float progresso = Mathf.Clamp01(
                tempo / duracao
            );

            float suavizado = Mathf.SmoothStep(
                0f,
                1f,
                progresso
            );

            painelInicial.alpha =
                1f - suavizado;

            onda.DefinirTransicao(
                progresso,
                corDestino
            );

            yield return null;
        }

        painelInicial.alpha = 0f;

        onda.DefinirTransicao(
            1f,
            corDestino
        );

        percurso.UsarVisualExterno();

        percurso.gameObject.SetActive(true);

        percurso.IniciarPercurso();

        onda.IniciarVisualPartida(percurso);

        Debug.Log(
            "[MINDFULNESS] Partida iniciada."
        );
    }

    private void OnDisable()
    {
        if (canvasTutorial != null)
            canvasTutorial.SetActive(false);

        StopAllCoroutines();

        if (tutorial != null)
        {
            tutorial.aoFinalizar.RemoveListener(
                AoFinalizarTutorial
            );
        }

        aguardandoTutorial = false;
        painelInicialLiberado = false;
    }
}
