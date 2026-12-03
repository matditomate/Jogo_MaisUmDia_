
using UnityEngine;
using UnityEngine.SceneManagement;

public class DialogoChegouCasa : MonoBehaviour
{
    [Header("Diálogos do primeiro dia")]
    [SerializeField] private string dialogoChegada = "1_segunda_casa_tarde";
    [SerializeField] private string dialogoAcordouCedo = "1_segunda_apos_comer_cedo";
    [SerializeField] private string dialogoAcordouAtrasado = "1_segunda_apos_comer_atrasado";

    private static bool voltouCasa = false;

    void Start()
    {
        if (!voltouCasa)
            return;

        voltouCasa = false;

        int dia = GameManager.instance.tempo.Dia;
        DataManager.instance.diaUltimaVoltaDaFaculdade = dia;

        if (dia == 1)
        {
            if (DialogueManager.Instance == null)
                Debug.LogError("DialogueManager não encontrado na cena.");
            else
            {
                DialogueManager.Instance.StartDialogue(dialogoChegada, AoTerminarDialogoCafe);
            }
        }

        GameManager.instance.tempo.DefinirHorario(16.0f);
        RotinaRobin.EncerrarCompromisso();
    }

    private void AoTerminarDialogoCafe(string resultado)
    {
        if (!isActiveAndEnabled)
            return;

        string dialogo = DataManager.instance.adiouDespertadorNoPrimeiroDia
            ? dialogoAcordouAtrasado
            : dialogoAcordouCedo;

        DialogueManager.Instance.StartDialogue(dialogo);
    }

    public static void MarcarVoltaCasa()
    {
        voltouCasa = true;
    }
}
