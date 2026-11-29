
using UnityEngine;

public class TriggerVassoura : MonoBehaviour
{
    [SerializeField] private GameObject canvasVarrerCasa;

    private void OnMouseDown()
    {
        if (CameraPanLateral.minigameAtivo)
        {
            return;
        }

        if (canvasVarrerCasa == null)
        {
            Debug.LogError("CanvasVarrerCasa não configurado!");
            return;
        }

        if (canvasVarrerCasa.activeSelf)
        {
            return;
        }

        CameraPanLateral.minigameAtivo = true;

        canvasVarrerCasa.SetActive(true);

        Debug.Log("Minigame Varrer Casa aberto!");
    }
}
