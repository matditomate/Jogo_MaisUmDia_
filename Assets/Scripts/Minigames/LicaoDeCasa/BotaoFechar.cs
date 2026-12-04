
using UnityEngine;

public class BotaoFechar : MonoBehaviour
{
    [Header("Configurações de UI")]
    public GameObject canvasMinigame;

    [Header("Cursores")]
    public CursorCustom cursorMaoPadrao;

    [SerializeField] private GameObject cafeDeitado;

    [Header("Sons do Minigame")]
    public AudioClip somEstudos;

    public void FecharMinigame()
    {
        if (canvasMinigame == null || !canvasMinigame.activeInHierarchy)
            return;

        Debug.Log("Clicou em sair");

        if (cafeDeitado != null)
            cafeDeitado.SetActive(true);

        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);

        if (cursorMaoPadrao != null)
        {
            cursorMaoPadrao.AtivarCursor();
        }

        Cursor.visible = true;

        if (somEstudos != null && GameManager.instance.som != null)
        {
            GameManager.instance.som.PararLooping();
        }

        canvasMinigame.SetActive(false);

        Debug.Log("Minigame da Licao de casa fechado");
    }
}
