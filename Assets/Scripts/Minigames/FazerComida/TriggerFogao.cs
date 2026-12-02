using UnityEngine;

public class TriggerFogao : MonoBehaviour
{
    [SerializeField]
    private GameObject canvasMinigameCozinha;

    public void AbrirMinigame()
    {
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