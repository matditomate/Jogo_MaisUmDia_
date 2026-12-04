using UnityEngine;

public class TriggerCama : MonoBehaviour
{
    [SerializeField, Range(0f, 23.99f)] private float horarioAcordar = 6f;
    [SerializeField] private DialogoQuartoRobin dialogoQuarto;
    public AudioClip somDormir;

    private int ultimoFrameDormiu = -1;

    public void Dormir()
    {
        if (ultimoFrameDormiu == Time.frameCount ||
            BloqueioInteracoesMinigame.HaMinigameAberto ||
            CameraPanLateral.minigameAtivo)
            return;

        var dialogos = DialogueManager.Instance;
        if (dialogos != null && dialogos.IsDialogueActive())
            return;

        var jogo = GameManager.instance;
        if (jogo == null)
            return;

        if (dialogoQuarto == null)
        {
            Debug.LogError("Diálogo da manhã não configurado na cama.", this);
            return;
        }

        ultimoFrameDormiu = Time.frameCount;

        jogo.som.TocarSFX(somDormir);
        if (jogo.rotinaQuinta.TentarDescansarAteProximoEvento())
            return;

        RotinaRobin.EncerrarCompromisso();
        jogo.tempo.AvancarParaProximoDia(horarioAcordar);

        if (BlocoDeNotasManager.Instance != null)
            BlocoDeNotasManager.Instance.IniciarNovoDia(jogo.tempo.Dia);

        DataManager.instance.dialogoManhaQuartoConcluido = false;
        dialogoQuarto.IniciarManha();
    }
}
