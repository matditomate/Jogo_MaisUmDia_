using UnityEngine;
using UnityEngine.SceneManagement;

public class DialogueMetro : MonoBehaviour
{
    [Header("Cenas")]
    [SerializeField] private string cenaVagao;
    [SerializeField] private string cenaSaladoRobin = "SalaRobinTeste";

    [Header("Diálogos Ink")]
    [SerializeField] private string dialogoAntesDoVagao = "1_segunda_metro";
    [SerializeField] private string dialogoMetroVolta = "1_segunda_metro_volta";

    private static bool voltouParaCasa = false;
    private static bool chegouAtrasado;

    private bool jaTrocouCena = false;
    private string cenaDestino;

    private void Start()
    {
        if (DialogueManager.Instance == null)
        {
            Debug.LogError("DialogueManager não encontrado na cena.");
            return;
        }

        string dialogo;
        if (voltouParaCasa)
        {
            voltouParaCasa = false;

            cenaDestino = cenaSaladoRobin;

            DialogoChegouCasa.MarcarVoltaCasa();

            dialogo = dialogoMetroVolta;
        }
        else
        {
            cenaDestino = cenaVagao;

            if (!chegouAtrasado)
                GameManager.instance.tempo.DefinirHorario(8.5f);

            chegouAtrasado = false;

            dialogo = dialogoAntesDoVagao;
        }

        int dia = GameManager.instance.tempo.Dia;
        if (dia == 1)
        {
            DialogueManager.Instance.StartDialogue(dialogo, AoTerminarDialogo);
        }
        else
        {
            AoTerminarDialogo(null);
        }
    }

    private void AoTerminarDialogo(string resultado)
    {
        if (jaTrocouCena)
            return;

        jaTrocouCena = true;

        if (string.IsNullOrEmpty(cenaDestino))
        {
            Debug.LogError("Cena de destino não foi configurada no Inspector.");
            return;
        }

        SceneManager.LoadScene(cenaDestino);
    }

    public static void IrAoMetroAtrasado(string cenaEstacao)
    {
        chegouAtrasado = true;
        SceneManager.LoadScene(cenaEstacao);
    }

    public static void VoltarParaCasa(string cenaEstacao)
    {
        if (string.IsNullOrEmpty(cenaEstacao))
        {
            Debug.LogError("Cena da estação não foi configurada no Inspector.");
            return;
        }

        voltouParaCasa = true;
        SceneManager.LoadScene(cenaEstacao);
    }
}
