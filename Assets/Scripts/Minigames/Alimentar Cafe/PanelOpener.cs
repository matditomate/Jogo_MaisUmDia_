
using UnityEngine;

public class PanelCafeOpener : MonoBehaviour
{
    [Header("Configurações de Objetos")]
    public GameObject worldRoot;
    public GameObject minigamePanel;
    public CursorCustom CursorMao;

    [Header("Componentes de Interface")]
    public CanvasGroup canvasGroup;
    public ScoopController scoop;

    [Header("Tutorial (opcional)")]
    public TutorialPanel tutorial;

    [Header("Referência do Jogo")]
    public Cafe cafe;

    private void Start()
    {
        if (tutorial != null)
            tutorial.aoFinalizar.AddListener(IniciarMinigame);
    }

    public void AbrirPanel()
    {
        if (GameManager.instance.statusCafe.Locked)
        {
            Debug.Log("[PANEL] Cafe esta travado, minigame nao abre.");
            return;
        }

        if (!BloqueioInteracoesMinigame.TentarAbrir(minigamePanel, TipoMinigame.AlimentarCafe))
        {
            return;
        }

        Debug.Log("[PANEL] Abrindo minigame");

        if (CursorMao != null)
            CursorMao.DesativarCursor();

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        RacaoDrop.jogoAtivo = false;

        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;
        canvasGroup.interactable = true;

        if (scoop != null)
        {
            scoop.transform.SetParent(minigamePanel.transform, false);
            scoop.transform.SetAsLastSibling();
            scoop.gameObject.SetActive(true);
            scoop.minigameAtivo = false;
            scoop.cheio = false;
            scoop.enabled = false;
        }

        if (tutorial != null)
            tutorial.Mostrar();
        else
            IniciarMinigame();
    }

    public void IniciarMinigame()
    {
        if (!RotinaRobin.PodeIniciarMinigame())
        {
            FecharPanel();
            return;
        }

        if (minigamePanel == null || !minigamePanel.activeInHierarchy)
            return;

        RacaoDrop.jogoAtivo = true;

        if (scoop != null)
        {
            scoop.minigameAtivo = true;
            scoop.enabled = true;
        }
    }

    public void FecharPanel()
    {
        if (minigamePanel == null || !minigamePanel.activeInHierarchy)
            return;

        Debug.Log("[PANEL] Fechando minigame");

        RacaoDrop.jogoAtivo = false;

        if (CursorMao != null)
            CursorMao.AtivarCursor();

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        Time.timeScale = 1f;

        if (scoop != null)
        {
            scoop.minigameAtivo = false;
            scoop.cheio = false;
            scoop.enabled = false;
            scoop.gameObject.SetActive(false);
        }

        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
        canvasGroup.interactable = false;

        minigamePanel.SetActive(false);
    }
}
