using UnityEngine;

public class Porta : MonoBehaviour
{
    [SerializeField] private string nomeProximaFase;
    [SerializeField] private string nomePortaDeDestino;
    [SerializeField] private float duracaoFade = 0.4f;

    public AudioClip somAbrir;

    public void IrProximaFase()
    {
        if (CameraPanLateral.minigameAtivo)
        {
            Debug.Log("Você não pode mudar de sala enquanto estiver no minigame!");
            return;
        }

        if (FadeManager.instance.Ocupado) return;

        if (!Application.CanStreamedLevelBeLoaded(nomeProximaFase))
        {
            Debug.LogError($"Cena '{nomeProximaFase}' não está no Build Settings.", this);
            return;
        }

        GameManager.instance.som.TocarSFX(somAbrir);
        GameManager.instance.som.AgendarSomDeFechar();
        DataManager.instance.portaDeDestino = nomePortaDeDestino;

        FadeManager.instance.IrParaCena(nomeProximaFase, duracaoFade);
    }
}