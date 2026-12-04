
using UnityEngine;

public class DialogoChegouCasa : MonoBehaviour
{
    [Header("Diálogos do primeiro dia")]
    [SerializeField] private string dialogoChegada = "1_segunda_casa_tarde";
    [SerializeField] private string dialogoAcordouCedo = "1_segunda_apos_comer_cedo";
    [SerializeField] private string dialogoAcordouAtrasado = "1_segunda_apos_comer_atrasado";
    [SerializeField] private string dialogoEscolhaAlmoco = "1_segunda_escolha_almoco";
    [SerializeField] private string dialogoBlocoDeNotasAtrasado = "1_segunda_todo_atrasado";

    [Header("Diálogos do segundo dia")]
    [SerializeField] private string dialogoChegadaTerca = "2_terca_casa_tarde";
    [SerializeField] private string dialogoChegadaTercaRota2 = "2_terca_casa_tarde_rota_2";

    private static bool voltouCasa = false;
    private InterfaceCozinha cozinhaAguardada;

    void Start()
    {
        if (!voltouCasa)
            return;

        voltouCasa = false;

        int dia = GameManager.instance.tempo.Dia;
        DataManager.instance.diaUltimaVoltaDaFaculdade = dia;
        GameManager.instance.tempo.DefinirHorario(16.0f);
        RotinaRobin.EncerrarCompromisso();

        if (DialogueManager.Instance == null)
        {
            Debug.LogError("DialogueManager não encontrado na chegada em casa.", this);
            return;
        }

        if (dia == 1)
        {
            DialogueManager.Instance.StartDialogue(dialogoChegada, AoTerminarDialogoCafe);
        }
        else if (dia == 2)
        {
            string dialogo = DataManager.instance.tercaDespedidaKaiRota2
                ? dialogoChegadaTercaRota2
                : dialogoChegadaTerca;
            DialogueManager.Instance.StartDialogue(dialogo);
        }
    }

    private void AoTerminarDialogoCafe(string resultado)
    {
        if (!isActiveAndEnabled)
            return;

        switch (resultado)
        {
            case "almoco_cozinhar":
                IniciarCozinha();
                break;
            case "almoco_sobras":
            case "almoco_encomendar":
                ContinuarDepoisDaRefeicao();
                break;
        }
    }

    private void IniciarCozinha()
    {
        LimparCozinhaAguardada();
        foreach (var cozinha in FindObjectsByType<InterfaceCozinha>(
            FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (cozinha.gameObject.scene == gameObject.scene)
            {
                cozinhaAguardada = cozinha;
                break;
            }
        }

        if (cozinhaAguardada == null)
        {
            Debug.LogError("Cozinha não encontrada para preparar o almoço. Escolha outra refeição ou tente novamente.", this);
            RepetirEscolhaAlmoco();
            return;
        }

        cozinhaAguardada.OnRefeicaoConcluida += ContinuarDepoisDaRefeicao;
        cozinhaAguardada.OnRefeicaoCancelada += RepetirEscolhaAlmoco;

        if (!BloqueioInteracoesMinigame.TentarAbrir(cozinhaAguardada.gameObject, TipoMinigame.Cozinhar))
        {
            Debug.LogWarning("Não foi possível abrir a cozinha para o almoço. A escolha da refeição será reaberta.", this);
            RepetirEscolhaAlmoco();
        }
    }

    private void RepetirEscolhaAlmoco()
    {
        LimparCozinhaAguardada();
        if (isActiveAndEnabled && DialogueManager.Instance != null)
            DialogueManager.Instance.StartDialogue(dialogoEscolhaAlmoco, AoTerminarDialogoCafe);
    }

    private void ContinuarDepoisDaRefeicao()
    {
        LimparCozinhaAguardada();
        if (!isActiveAndEnabled || DialogueManager.Instance == null)
            return;

        if (DataManager.instance.adiouDespertadorNoPrimeiroDia)
            DialogueManager.Instance.StartDialogue(dialogoAcordouAtrasado, _ => AbrirBlocoDeNotas());
        else
            DialogueManager.Instance.StartDialogue(dialogoAcordouCedo);
    }

    private void AbrirBlocoDeNotas()
    {
        if (!isActiveAndEnabled)
            return;

        var celular = FindFirstObjectByType<HoverCelular>();
        if (celular == null)
        {
            Debug.LogError("Celular não encontrado para o tutorial de tarefas depois do almoço.", this);
            return;
        }

        celular.AbrirBlocoDeNotasAutomaticamente(() =>
        {
            if (isActiveAndEnabled && DialogueManager.Instance != null)
                DialogueManager.Instance.StartDialogue(dialogoBlocoDeNotasAtrasado);
        });
    }

    private void LimparCozinhaAguardada()
    {
        if (cozinhaAguardada == null)
            return;

        cozinhaAguardada.OnRefeicaoConcluida -= ContinuarDepoisDaRefeicao;
        cozinhaAguardada.OnRefeicaoCancelada -= RepetirEscolhaAlmoco;
        cozinhaAguardada = null;
    }

    private void OnDestroy()
    {
        LimparCozinhaAguardada();
    }

    public static void MarcarVoltaCasa()
    {
        voltouCasa = true;
    }
}
