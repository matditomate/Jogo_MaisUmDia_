using UnityEngine;

public class TriggerFogao : MonoBehaviour
{
    [SerializeField]
    private GameObject canvasMinigameCozinha;

    [SerializeField] private Texture2D cursorInteracao;
    [SerializeField] private CursorCustom cursorMaoPadrao;

    private Vector2 hotspot = Vector2.zero;

    private void OnMouseEnter()
    {
        if (cursorInteracao != null)
        {
            Cursor.SetCursor(cursorInteracao, hotspot, CursorMode.Auto);
        }
    }

    private void OnMouseExit()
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

    public void AbrirMinigame()
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        Cursor.visible = false;
        if (canvasMinigameCozinha == null)
        {
            Debug.LogError(
                "[COZINHA] Canvas nao configurado."
            );

            return;
        }

        BloqueioInteracoesMinigame.TentarAbrir(
            canvasMinigameCozinha,
            TipoMinigame.Cozinhar
        );
    }
}