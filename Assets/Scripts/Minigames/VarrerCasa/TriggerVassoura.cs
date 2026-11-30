
using UnityEngine;

public class TriggerVassoura : MonoBehaviour
{
    [SerializeField] private GameObject canvasVarrerCasa;

    private void OnMouseDown()
    {
        AbrirMinigame();
    }

    public void AbrirMinigame()
    {
        BloqueioInteracoesMinigame.TentarAbrir(canvasVarrerCasa);
        if (canvasVarrerCasa == null)
        {
            Debug.LogError("CanvasVarrerCasa nao configurado!");
            return;
        }

        BloqueioInteracoesMinigame.TentarAbrir(canvasVarrerCasa);
    }
}
