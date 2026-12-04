using UnityEngine;

public class DialogoCampusFaculdade : MonoBehaviour
{
    [Header("Cena após os diálogos do campus")]
    [SerializeField] private string cenaEstacao = "Estacao";

    [Header("Diálogos Ink após a aula")]
    [SerializeField] private string dialogoFimDaAula = "1_segunda_salaAula";
    [SerializeField] private string dialogoFimDaAulaDia2 = "2_terca_almoco_kai";

    private bool jaTrocouCena;
    private bool efeitoEstagioAplicado;

    private void Start()
    {
        if (DialogueManager.Instance == null)
        {
            Debug.LogError("DialogueManager não encontrado no campus da faculdade.", this);
            return;
        }

        if (GameManager.instance == null)
        {
            Debug.LogError("GameManager não encontrado. Inicie o jogo pela cena de bootstrap.", this);
            return;
        }

        int dia = GameManager.instance.tempo.Dia;
        string dialogo = dia == 1 ? dialogoFimDaAula
            : dia == 2 ? dialogoFimDaAulaDia2 : null;

        if (!string.IsNullOrEmpty(dialogo))
        {
            DialogueManager.Instance.StartDialogue(dialogo, AoTerminarDialogo,
                dia == 2 ? AoEscolherAlmocoTerca : null);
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

        if (string.IsNullOrEmpty(cenaEstacao))
        {
            Debug.LogError("Cena da estação não foi configurada no campus da faculdade.", this);
            return;
        }

        jaTrocouCena = true;

        if (GameManager.instance.tempo.Dia == 2)
            DataManager.instance.tercaDespedidaKaiRota2 = resultado == "terca_kai_rota_2";

        DialogueMetro.VoltarParaCasa(cenaEstacao);
    }
}
