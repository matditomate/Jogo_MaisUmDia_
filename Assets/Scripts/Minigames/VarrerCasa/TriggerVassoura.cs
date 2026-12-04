using UnityEngine;

public class TriggerVassoura : MonoBehaviour
{
    [SerializeField]
    private GameObject canvasVarrerCasa;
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
    private void OnMouseDown()
    {
        AbrirMinigame();
    }

    public void AbrirMinigame()
    {
        if (canvasVarrerCasa == null)
        {
            Debug.LogError(
                "CanvasVarrerCasa nao configurado!"
            );

            return;
        }

        BloqueioInteracoesMinigame.TentarAbrir(
            canvasVarrerCasa,
            TipoMinigame.VarrerCasa
        );
    }
}