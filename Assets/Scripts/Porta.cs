using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Porta : MonoBehaviour
{
    [SerializeField] private string nomeProximaFase;
    [SerializeField] private string nomePortaDeDestino;

    public AudioClip somAbrir;

    public void IrProximaFase()
    {
        if (BloqueioInteracoesMinigame.HaMinigameAberto ||
            CameraPanLateral.minigameAtivo)
        {
            Debug.Log("[MINIGAME] Mudanca de cena bloqueada.");
            return;
        }

        GameManager.instance.som.TocarSFX(somAbrir);
        GameManager.instance.som.AgendarSomDeFechar();

        DataManager.instance.portaDeDestino = nomePortaDeDestino;
        SceneManager.LoadScene(this.nomeProximaFase);
    }
}
