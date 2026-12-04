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
    [SerializeField] private string dialogoDepoisDoMinigameDia2 = "2_terca_metro2";
    [SerializeField] private string dialogoFimDaAulaDia2 = "2_terca_almoco_kai";

    private static bool voltouDaAula;

    private bool retornoDaAula;
    private bool jaTrocouCena;
    private bool efeitoEstagioAplicado;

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

        int dia = GameManager.instance.tempo.Dia;
        string dialogo = null;
        if (dia == 1)
        {
            dialogo = retornoDaAula ? dialogoFimDaAula : dialogoDepoisDoMinigame;
        }
        else if (dia == 2)
        {
            dialogo = retornoDaAula ? dialogoFimDaAulaDia2 : dialogoDepoisDoMinigameDia2;
        }

        if (!string.IsNullOrEmpty(dialogo))
        {
            DialogueManager.Instance.StartDialogue(dialogo, AoTerminarDialogo,
                retornoDaAula && dia == 2 ? AoEscolherAlmocoTerca : null);
        }
        else
        {
            AoTerminarDialogo(null);
        }
    }

    private void AoEscolherAlmocoTerca(string resultado)
    {
        if (efeitoEstagioAplicado)
            return;

        switch (resultado)
        {
            case "estagio_pensamento_negativo":
            case "estagio_pensamento_sem_valor":
                GameManager.instance.statusRobin.AlterarAnsiedade(1);
                GameManager.instance.statusRobin.AlterarProgresso(-1);
                break;
            case "estagio_pensamento_positivo":
                GameManager.instance.statusRobin.AlterarProgresso(1);
                break;
            default:
                return;
        }

        efeitoEstagioAplicado = true;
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

        if (retornoDaAula && GameManager.instance.tempo.Dia == 2)
            DataManager.instance.tercaDespedidaKaiRota2 = resultado == "terca_kai_rota_2";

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
