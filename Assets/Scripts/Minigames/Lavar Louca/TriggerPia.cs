using UnityEngine;

public class TriggerPia : MonoBehaviour
{
    [Header("Minigame e Tutorial")]
    [SerializeField] private GameObject canvasMinigame;
    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private bool cursorVisivelNoMinigame = false;
    [SerializeField] private GameObject painelMinigameLouca;
    public static bool minigameBloqueado = false;
    private bool emTutorial = false;

    [Header("Cursores")]
    [SerializeField] private Texture2D cursorInteracao;
    [SerializeField] private CursorCustom cursorMaoPadrao;

    private Vector2 hotspot = Vector2.zero;

    private void Start()
    {
        if (tutorialPanel != null)
            tutorialPanel.SetActive(false);

        if (canvasMinigame != null)
            canvasMinigame.SetActive(false);
    }

    private void OnMouseEnter()
    {
        if (!minigameBloqueado &&
            !emTutorial &&
            CooldownMinigames.PodeJogar(TipoMinigame.LavarLouca) &&
            !BloqueioInteracoesMinigame.HaMinigameAberto &&
            !CameraPanLateral.minigameAtivo)
        {
            if (cursorInteracao != null)
            {
                Cursor.SetCursor(cursorInteracao, hotspot, CursorMode.Auto);
            }
        }
    }

    private void OnMouseExit()
    {
        if (!BloqueioInteracoesMinigame.HaMinigameAberto &&
            !CameraPanLateral.minigameAtivo)
        {
            if (cursorMaoPadrao != null)
            {
                cursorMaoPadrao.AtivarCursor();
            }
            else
            {
                Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
            }
        }
    }

    private void OnMouseDown()
    {
        Debug.Log("[TriggerPia] OnMouseDown disparou.");
        AbrirMinigame();
    }

    public void AbrirMinigame()
    {
        if (minigameBloqueado)
        {
            Debug.Log("[TriggerPia] Bloqueado: a louca ja esta limpa!");
            return;
        }

        if (emTutorial)
        {
            Debug.Log("[TriggerPia] Ja esta em tutorial.");
            return;
        }

        if (!BloqueioInteracoesMinigame.TentarAbrir(canvasMinigame, TipoMinigame.LavarLouca))
        {
            Debug.LogWarning("[TriggerPia] BloqueioInteracoesMinigame.TentarAbrir retornou FALSE.");
            return;
        }

        if (tutorialPanel != null)
        {
            emTutorial = true;
            tutorialPanel.SetActive(true);
            Debug.Log("[TriggerPia] tutorialPanel ativado: " + tutorialPanel.activeSelf);

            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
            Cursor.visible = true;
            return;
        }

        IniciarMinigame();
    }

    // Chame este método no OnClick do botão/imagem dentro do tutorialPanel
    public void FecharTutorialEIniciarMinigame()
    {
        Debug.Log("[TriggerPia] FecharTutorialEIniciarMinigame chamado. emTutorial = " + emTutorial);

        if (!emTutorial)
        {
            return;
        }

        emTutorial = false;

        if (tutorialPanel != null)
            tutorialPanel.SetActive(false);

        IniciarMinigame();
    }

    private void IniciarMinigame()
    {
        Debug.Log("[TriggerPia] Iniciando minigame.");

        if (canvasMinigame != null)
            canvasMinigame.SetActive(true);

        if (painelMinigameLouca != null)
            painelMinigameLouca.SetActive(true);

        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        Cursor.visible = cursorVisivelNoMinigame;
    }

    public void DesbloquearPia()
    {
        minigameBloqueado = false;
        Debug.Log("[TriggerPia] A pia esta suja de novo!");
    }
}