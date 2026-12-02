
using UnityEngine;

public class TriggerPlanta : MonoBehaviour
{
    [SerializeField] private GameObject canvasMinigame;
    [SerializeField] private GameObject fundoSala;
    [SerializeField] private GameObject fundoSacada;

    public static bool minigameBloqueado = false;

    [SerializeField] private Texture2D cursorInteracao;
    [SerializeField] private CursorCustom cursorMaoPadrao;

    private Vector2 hotspot = Vector2.zero;

    private void OnMouseEnter()
    {
        if (!minigameBloqueado &&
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

    public void AbrirMinigameRegar()
    {
        if (minigameBloqueado)
        {
            return;
        }

        if (!BloqueioInteracoesMinigame.TentarAbrir(canvasMinigame, TipoMinigame.RegarPlantas))
        {
            return;
        }

        if (fundoSacada != null)
            fundoSacada.SetActive(false);

        if (fundoSala != null)
            fundoSala.SetActive(false);

        Cursor.visible = false;
    }

    public void FecharMinigameRegar()
    {
        if (canvasMinigame == null || !canvasMinigame.activeInHierarchy)
        {
            return;
        }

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
