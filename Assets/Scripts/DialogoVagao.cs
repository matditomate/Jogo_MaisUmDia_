using UnityEngine;
using UnityEngine.SceneManagement;

public class DialogoVagao : MonoBehaviour
{
    [Header("Cena após sair do vagão")]
    [SerializeField] private string cenaEstacao = "EstacaoVolta";

    [Header("Diálogo Ink")]
    [SerializeField] private string dialogoInk = "1_segunda_vagao";
    [SerializeField] private string dialogoInkDia2 = "2_terca_vagao";

    [SerializeField] private HudManager hudGlobalPrefab;

    private bool jaTrocouCena = false;
    private bool jaTeveMinigame = false;

    private void Start()
    {
        RotinaRobin.IniciarCompromisso();
        if (DialogueManager.Instance == null)
        {
            Debug.LogError("DialogueManager não encontrado na cena.");
            return;
        }

        int dia = GameManager.instance.tempo.Dia;
        string dialogo = dia == 1 ? dialogoInk
            : dia == 2 ? dialogoInkDia2 : null;
        if (!string.IsNullOrEmpty(dialogo))
        {
            DialogueManager.Instance.StartDialogue(dialogo, AoTerminarDialogo);
        }
        else
        {
            AoTerminarDialogo(null);
        }
    }
    
    private void Update()
    {
        if (jaTeveMinigame && DataManager.instance.ansiedadeRobin < 10)
            PosMinigame();
    }

    private void AoTerminarDialogo(string resultado)
    {
        if (jaTeveMinigame)
            return;

        int dia = GameManager.instance.tempo.Dia;
        int aumentoAnsiedade = dia == 1 ? 10 : dia == 2 ? 1 : 0;
        bool vaiEntrarEmCrise = DataManager.instance.ansiedadeRobin + aumentoAnsiedade >= 10;

        if (vaiEntrarEmCrise &&
            (HudManager.instance == null || !HudManager.instance.ProntoParaAnsiedade))
        {
            if (hudGlobalPrefab == null || !hudGlobalPrefab.ProntoParaAnsiedade)
            {
                Debug.LogError("O HUD do vagão está sem o painel do minigame de ansiedade.", this);
                return;
            }

            Instantiate(hudGlobalPrefab);
        }

        jaTeveMinigame = true;
        GameManager.instance.statusRobin.AlterarAnsiedade(aumentoAnsiedade);
    }

    private void PosMinigame()
    {
        if (jaTrocouCena)
            return;

        jaTrocouCena = true;

        if (string.IsNullOrEmpty(cenaEstacao))
        {
            Debug.LogError("Nome da cena da estação não foi colocado no Inspector.");
            return;
        }

        SceneManager.LoadScene(cenaEstacao);
    }
    
}
