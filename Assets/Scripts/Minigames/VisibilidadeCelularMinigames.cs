
using UnityEngine;

[DisallowMultipleComponent]
public class VisibilidadeCelularMinigames : MonoBehaviour
{
    [Header("Referencias")]

    [SerializeField]
    private CanvasGroup grupoCelular;

    [SerializeField]
    private HoverCelular hoverCelular;

    private bool ocultadoPeloScript;

    private float alphaAnterior;
    private bool interactableAnterior;
    private bool raycastsAnterior;

    private void LateUpdate()
    {
        if (!Application.isPlaying ||
            grupoCelular == null ||
            hoverCelular == null)
        {
            return;
        }

        bool existeMinigame =
            BloqueioInteracoesMinigame.HaMinigameAberto ||
            CameraPanLateral.minigameAtivo;

        bool deveOcultar =
            existeMinigame &&
            !hoverCelular.celUsando;

        if (deveOcultar == ocultadoPeloScript)
            return;

        if (deveOcultar)
        {
            OcultarCelular();
        }
        else
        {
            RestaurarCelular();
        }
    }

    private void OcultarCelular()
    {
        alphaAnterior = grupoCelular.alpha;
        interactableAnterior = grupoCelular.interactable;
        raycastsAnterior = grupoCelular.blocksRaycasts;

        grupoCelular.alpha = 0f;
        grupoCelular.interactable = false;
        grupoCelular.blocksRaycasts = false;

        ocultadoPeloScript = true;
    }

    private void RestaurarCelular()
    {
        if (!ocultadoPeloScript)
            return;

        ocultadoPeloScript = false;

        if (grupoCelular == null)
            return;

        grupoCelular.alpha = alphaAnterior;
        grupoCelular.interactable = interactableAnterior;
        grupoCelular.blocksRaycasts = raycastsAnterior;
    }

    private void OnDisable()
    {
        RestaurarCelular();
    }
}
