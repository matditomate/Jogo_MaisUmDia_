
using UnityEngine;
using UnityEngine.SceneManagement;

public class DialogoChegouCasa : MonoBehaviour
{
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
                DialogueManager.Instance.StartDialogue("1_segunda_casa_tarde");
            }
        }

        GameManager.instance.tempo.DefinirHorario(16.0f);
        RotinaRobin.EncerrarCompromisso();
    }

    public static void MarcarVoltaCasa()
    {
        voltouCasa = true;
    }
}
