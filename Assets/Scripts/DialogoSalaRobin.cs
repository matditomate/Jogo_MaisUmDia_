using UnityEngine;

[RequireComponent(typeof(Porta))]
public class DialogoSalaRobin : MonoBehaviour
{
    [SerializeField] private string dialogoSaida = "preparar_para_faculdade";
    [SerializeField] private string dialogoSaidaDia2 = "2_terca_preparar_faculdade";

    public void AoClicarPortaMetro()
    {
        if (CameraPanLateral.minigameAtivo)
            return;

        int dia = GameManager.instance.tempo.Dia;
        if (DataManager.instance.diaUltimaVoltaDaFaculdade == dia ||
            DataManager.instance.diaSemFaculdade == dia)
            return;

        var dialogos = DialogueManager.Instance;
        if (dialogos != null && dialogos.IsDialogueActive())
            return;

        var porta = GetComponent<Porta>();
        string dialogo = dia == 1 ? dialogoSaida
            : dia == 2 ? dialogoSaidaDia2 : null;
        if (!string.IsNullOrEmpty(dialogo))
        {
            if (dialogos == null)
            {
                Debug.LogError("DialogueManager não encontrado na sala da Robin.", this);
                return;
            }

            dialogos.StartDialogue(dialogo, _ => porta.IrProximaFase());
        }
        else
        {
            porta.IrProximaFase();
        }
    }
}
