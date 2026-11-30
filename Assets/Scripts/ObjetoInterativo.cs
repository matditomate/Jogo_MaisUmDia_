
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class ObjetoInterativo : MonoBehaviour, IPointerClickHandler
{
    [Header("O que acontece ao clicar?")]
    public UnityEvent acaoAoClicar;

    [SerializeField] private bool permitirDuranteMinigame = false;

    public void OnPointerClick(PointerEventData eventData)
    {
        AoClicar();
    }

    public void AoClicar()
    {
        if (!permitirDuranteMinigame &&
            (BloqueioInteracoesMinigame.HaMinigameAberto ||
             CameraPanLateral.minigameAtivo))
        {
            return;
        }

        acaoAoClicar?.Invoke();
    }
}
