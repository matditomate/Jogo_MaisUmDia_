using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Porta : MonoBehaviour
{
    [SerializeField] private string nomeProximaFase;
    [SerializeField] private string nomePortaDeDestino;

    public AudioClip somAbrir;

    public void IrProximaFase()
    {
        if (FadeManager.instance != null && FadeManager.instance.Ocupado)
            return;

        if (BloqueioInteracoesMinigame.HaMinigameAberto ||
            CameraPanLateral.minigameAtivo)
        {
            Debug.Log("[MINIGAME] Mudanca de cena bloqueada.");
            return;
        }

        GameManager.instance.som.TocarSFX(somAbrir);
        GameManager.instance.som.AgendarSomDeFechar();

        DataManager.instance.portaDeDestino = nomePortaDeDestino;
        FadeManager.TrocarCena(nomeProximaFase);
    }
}
