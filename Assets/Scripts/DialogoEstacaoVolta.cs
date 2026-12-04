using UnityEngine;

public class DialogoEstacaoVolta : MonoBehaviour
{
    [Header("Cenas")]
    [SerializeField] private string cenaSalaDeAula = "SaladeAula";

    [Header("Diálogos Ink")]
    [SerializeField] private string dialogoDepoisDoMinigame = "1_segunda_metro2";
    [SerializeField] private string dialogoDepoisDoMinigameDia2 = "2_terca_metro2";

    private bool jaTrocouCena;

    private void Start()
    {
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
            dialogo = dialogoDepoisDoMinigame;
        }
        else if (dia == 2)
        {
            dialogo = dialogoDepoisDoMinigameDia2;
        }

        if (!string.IsNullOrEmpty(dialogo))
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

        if (string.IsNullOrEmpty(cenaSalaDeAula))
        {
            Debug.LogError("Cena de destino não foi configurada na EstacaoVolta.", this);
            return;
        }

        jaTrocouCena = true;

        FadeManager.TrocarCena(cenaSalaDeAula);
    }
}
