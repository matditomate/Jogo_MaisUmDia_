
using UnityEngine;

public class TriggerPia : MonoBehaviour
{
    [SerializeField] private GameObject canvasMinigame;

    public static bool minigameBloqueado = false;

    [SerializeField] private Texture2D cursorInteracao;
    [SerializeField] private CursorCustom cursorMaoPadrao;

    private Vector2 hotspot = Vector2.zero;

    private void OnMouseEnter()
    {
        if (!minigameBloqueado &&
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
        AbrirMinigame();
    }

    public void AbrirMinigame()
    {
        if (minigameBloqueado)
        {
            Debug.Log("A louca ja esta limpa!");
            return;
        }

        if (!BloqueioInteracoesMinigame.TentarAbrir(canvasMinigame, TipoMinigame.LavarLouca))
        {
            return;
        }

        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        Cursor.visible = false;
    }

    public void DesbloquearPia()
    {
        minigameBloqueado = false;
        Debug.Log("A pia esta suja de novo!");
    }
}
