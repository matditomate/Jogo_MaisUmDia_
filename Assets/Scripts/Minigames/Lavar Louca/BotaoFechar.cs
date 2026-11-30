using UnityEngine;

public class MinigameUILouca : MonoBehaviour
{
    [Header("Configurações de UI")]
    public GameObject canvasMinigame;

    [Header("Cursores")]
    public CursorCustom cursorMaoPadrao;

    public void FecharMinigame()
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        
        if (cursorMaoPadrao != null)
        {
            cursorMaoPadrao.AtivarCursor();
        }
        
        Cursor.visible = true;

        if (canvasMinigame != null)
        {
            canvasMinigame.SetActive(false);
        }

        Debug.Log("Minigame da Pia cancelado pelo jogador. Status preservados.");
    }
}