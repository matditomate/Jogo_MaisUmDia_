
using UnityEngine;

public class TriggerLicaoDeCasa : MonoBehaviour
{
    [Header("Configurações de UI")]
    [SerializeField] private GameObject canvasMinigame;
    [SerializeField] private GameObject cafeDeitado;

    public static bool minigameBloqueado = false;

    [Header("Cursores")]
    [SerializeField] private Texture2D cursorInteracao;
    [SerializeField] private CursorCustom cursorMaoPadrao;

    private Vector2 hotspot = Vector2.zero;

    [Header("Sons do Minigame")]
    public AudioClip somEstudos;

    private void OnMouseEnter()
    {
        if (!minigameBloqueado &&
            !BloqueioInteracoesMinigame.HaMinigameAberto &&
            !CameraPanLateral.minigameAtivo &&
            cursorInteracao != null)
        {
            Cursor.SetCursor(cursorInteracao, hotspot, CursorMode.Auto);
        }
    }

    private void OnMouseExit()
    {
        if (!BloqueioInteracoesMinigame.HaMinigameAberto &&
            !CameraPanLateral.minigameAtivo)
        {
            if (cursorMaoPadrao != null)
                cursorMaoPadrao.AtivarCursor();
            else
                Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        }
    }

    private void OnMouseDown()
    {
        AbrirPanel();
    }

    public void AbrirPanel()
    {
        if (minigameBloqueado)
            return;

        if (!BloqueioInteracoesMinigame.TentarAbrir(canvasMinigame))
            return;

        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        if (cafeDeitado != null)
            cafeDeitado.SetActive(false);

        if (cursorMaoPadrao != null)
            cursorMaoPadrao.AtivarCursor();

        if (somEstudos != null)
        {
            GameManager.instance.som.TocarLooping(somEstudos);
        }
    }

    public void FecharPanel()
    {
        if (canvasMinigame == null || !canvasMinigame.activeInHierarchy)
            return;

        if (cursorMaoPadrao != null)
            cursorMaoPadrao.AtivarCursor();

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        if (cafeDeitado != null)
            cafeDeitado.SetActive(true);

        if (somEstudos != null && GameManager.instance.som != null)
        {
            GameManager.instance.som.PararLooping();
        }

        canvasMinigame.SetActive(false);
    }
}
