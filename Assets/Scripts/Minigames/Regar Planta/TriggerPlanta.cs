using UnityEngine;

public class TriggerPlanta : MonoBehaviour
{
    [Header("Minigame e Cenário")]
    [SerializeField] private GameObject canvasMinigame;
    [SerializeField] private GameObject fundoSala;
    [SerializeField] private GameObject fundoSacada;
    [SerializeField] private GameObject objetoAoFinalizarMinigame;

    [Header("Tutorial do Minigame")]
    [SerializeField] private GameObject painelTutorial;
    [SerializeField] private bool cursorVisivelNoMinigame = false;

    public static bool minigameBloqueado = false;
    private bool emTutorial = false;

    [Header("Cursores")]
    [SerializeField] private Texture2D cursorInteracao;
    [SerializeField] private CursorCustom cursorMaoPadrao;

    private Vector2 hotspot = Vector2.zero;

    private void Start()
    {
        if (painelTutorial != null)
            painelTutorial.SetActive(false);

        if (canvasMinigame != null)
            canvasMinigame.SetActive(false);
    }

    private void OnMouseEnter()
    {
        if (!minigameBloqueado &&
            !emTutorial &&
            CooldownMinigames.PodeJogar(TipoMinigame.RegarPlantas) &&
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
        if (!emTutorial &&
            !BloqueioInteracoesMinigame.HaMinigameAberto &&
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

    public void AbrirMinigameRegar()
    {
        if (minigameBloqueado || emTutorial)
        {
            return;
        }

        // Reserva o bloqueio global para impedir abrir outros minigames ao mesmo tempo
        if (!BloqueioInteracoesMinigame.TentarAbrir(canvasMinigame, TipoMinigame.RegarPlantas))
        {
            return;
        }

        if (fundoSacada != null)
            fundoSacada.SetActive(false);

        if (fundoSala != null)
            fundoSala.SetActive(false);

        // Opcional: desativa a vassoura automaticamente ao abrir o tutorial/minigame
        if (objetoAoFinalizarMinigame != null)
            objetoAoFinalizarMinigame.SetActive(false);

        // Se houver painel de tutorial, abre ele primeiro e mantém o minigame aguardando
        if (painelTutorial != null)
        {
            emTutorial = true;
            painelTutorial.SetActive(true);

            if (canvasMinigame != null)
                canvasMinigame.SetActive(false);

            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
            Cursor.visible = true;
            return;
        }

        IniciarGameplayMinigame();
    }

    // Chame este método no OnClick do botão/painel de tutorial
    public void FecharTutorialEIniciarMinigame()
    {
        if (!emTutorial)
        {
            return;
        }

        emTutorial = false;

        if (painelTutorial != null)
            painelTutorial.SetActive(false);

        IniciarGameplayMinigame();
    }

    private void IniciarGameplayMinigame()
    {
        if (canvasMinigame != null)
            canvasMinigame.SetActive(true);

        Cursor.visible = cursorVisivelNoMinigame;
    }

    public void FecharMinigameRegar()
    {
        // Reativa a vassoura quando o minigame termina/fecha
        if (objetoAoFinalizarMinigame != null)
            objetoAoFinalizarMinigame.SetActive(true);
            
        if (!emTutorial && (canvasMinigame == null || !canvasMinigame.activeInHierarchy))
        {
            return;
        }

        emTutorial = false;

        if (painelTutorial != null)
            painelTutorial.SetActive(false);

        if (canvasMinigame != null)
            canvasMinigame.SetActive(false);

        if (fundoSacada != null)
            fundoSacada.SetActive(true);

        if (fundoSala != null)
            fundoSala.SetActive(true);


        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        Cursor.visible = true;
    }

    private void OnMouseDown()
    {
        AbrirMinigameRegar();
    }
}