
using UnityEngine;

public class MinigameUIPlanta : MonoBehaviour
{
    [Header("Configurações de UI")]
    public GameObject panelMinigame;

    [SerializeField] private GameObject fundoSala;
    [SerializeField] private GameObject fundoSacada;
    [SerializeField] private GameObject objetoVassoura;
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

        if (fundoSacada != null)
            fundoSacada.SetActive(true);

        if (fundoSala != null)
            fundoSala.SetActive(true);

        if (objetoVassoura != null)
            objetoVassoura.SetActive(true);

        if (panelMinigame != null)
            panelMinigame.SetActive(false);

        Debug.Log("[PLANTEI] Minigame de regar cancelado. Progresso descartado.");
    }
}
