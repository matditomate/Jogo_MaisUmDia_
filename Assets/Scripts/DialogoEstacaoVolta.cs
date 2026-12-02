using UnityEngine;
using UnityEngine.SceneManagement;

public class DialogoEstacaoVolta : MonoBehaviour
{
    [Header("Cenas")]
    [SerializeField] private string cenaSalaDeAula = "SaladeAula";
    [SerializeField] private string cenaEstacao = "Estacao";

    [Header("Diálogos Ink")]
    [SerializeField] private string dialogoDepoisDoMinigame = "1_segunda_metro2";
    [SerializeField] private string dialogoFimDaAula = "1_segunda_salaAula";

    private static bool voltouDaAula;

    private bool retornoDaAula;
    private bool jaTrocouCena;

    private void Start()
    {
        retornoDaAula = voltouDaAula;
        voltouDaAula = false;

        if (DialogueManager.Instance == null)
        {
            Debug.LogError("DialogueManager não encontrado na cena EstacaoVolta.", this);
            return;
        }

        if (GameManager.instance == null)
        {
            Debug.LogError("GameManager não encontrado. Inicie o jogo pela cena de bootstrap.", this);
            return;
        }

        if (GameManager.instance.tempo.Dia == 1)
        {
            string dialogo = retornoDaAula ? dialogoFimDaAula : dialogoDepoisDoMinigame;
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

        string cenaDestino = retornoDaAula ? cenaEstacao : cenaSalaDeAula;
        if (string.IsNullOrEmpty(cenaDestino))
        {
            Debug.LogError("Cena de destino não foi configurada na EstacaoVolta.", this);
            return;
        }

        jaTrocouCena = true;

        if (retornoDaAula)
            DialogueMetro.VoltarParaCasa(cenaDestino);
        else
            SceneManager.LoadScene(cenaDestino);
    }

    public static void VoltarDaAula(string cenaEstacaoVolta)
    {
        if (string.IsNullOrEmpty(cenaEstacaoVolta))
        {
            Debug.LogError("Cena EstacaoVolta não foi configurada no Inspector.");
            return;
        }

        voltouDaAula = true;
        SceneManager.LoadScene(cenaEstacaoVolta);
    }
}
