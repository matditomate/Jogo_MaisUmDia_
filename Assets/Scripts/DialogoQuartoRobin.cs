using UnityEngine;

public class DialogoQuartoRobin : MonoBehaviour
{
    private const string EscolhaAdiarDespertador = "despertador_snooze";

    [SerializeField] private string dialogoSonho = "sonho";
    [SerializeField] private GameObject telaPretaSonho;
    [SerializeField] private string dialogoManha = "1_segunda_6_quarto";
    [SerializeField] private string dialogoManhaOutrosDias = "Quarto_manha";
    [SerializeField] private string dialogoManhaTerca = "2_terca_6_quarto";
    [SerializeField] private string dialogoManhaQuinta = "4_quinta_6_quarto";
    [SerializeField] private string dialogoQuintaAcordou = "4_quinta_10_quarto";
    [SerializeField] private string dialogoPreparo = "preparar_para_faculdade";
    [SerializeField] private string dialogoBlocoDeNotas = "bloco_tarefas_tutorial";
    [SerializeField] private string cenaEstacao = "Estacao";
    [SerializeField] private AudioSource despertador;

    private void Awake()
    {
        if (despertador != null)
            despertador.playOnAwake = false;

        PararDespertador();
        MostrarTelaPreta(false);
    }

    private void Start()
    {
        IniciarManha();
    }

    public void IniciarManha()
    {
        if (!isActiveAndEnabled || DataManager.instance.dialogoManhaQuartoConcluido)
            return;

        var dialogos = DialogueManager.Instance;
        if (dialogos == null)
        {
            Debug.LogError("DialogueManager não encontrado no quarto da Robin.", this);
            return;
        }

        if (dialogos.IsDialogueActive())
            return;

        if (GameManager.instance.tempo.Dia == 1)
        {
            MostrarTelaPreta(true);
            dialogos.StartDialogue(dialogoSonho, AoTerminarSonho);

            if (!dialogos.IsDialogueActive())
                MostrarTelaPreta(false);
        }
        else
        {
            IniciarDialogoManha();
        }
    }

    private void AoTerminarSonho(string resultado)
    {
        MostrarTelaPreta(false);

        if (!isActiveAndEnabled)
            return;

        IniciarDialogoManha();
    }

    private void IniciarDialogoManha()
    {
        if (despertador != null)
            despertador.Play();

        string dialogo = GameManager.instance.tempo.Dia switch
        {
            1 => dialogoManha,
            2 => dialogoManhaTerca,
            4 => dialogoManhaQuinta,
            _ => dialogoManhaOutrosDias
        };

        DialogueManager.Instance.StartDialogue(dialogo, AoTerminarDialogo, AoEscolherDespertador);

        if (!DialogueManager.Instance.IsDialogueActive())
            PararDespertador();
    }

    private void MostrarTelaPreta(bool mostrar)
    {
        if (telaPretaSonho != null)
            telaPretaSonho.SetActive(mostrar);
    }

    private void OnDisable()
    {
        MostrarTelaPreta(false);
        PararDespertador();
    }

    private void AoTerminarDialogo(string resultado)
    {
        PararDespertador();

        if (resultado == "despertador_levantar" || resultado == "terca_despertador_levantar")
        {
            DataManager.instance.dialogoManhaQuartoConcluido = true;
            if (GameManager.instance.tempo.Dia == 1)
                DataManager.instance.adiouDespertadorNoPrimeiroDia = false;

            GameManager.instance.tempo.DefinirHorario(6f);

            RotinaRobin.IniciarManha();

            if (GameManager.instance.tempo.Dia == 1)
            {
                var celular = FindFirstObjectByType<HoverCelular>();
                if (celular != null)
                    celular.AbrirBlocoDeNotasAutomaticamente(() =>
                    {
                        if (isActiveAndEnabled && DialogueManager.Instance != null)
                            DialogueManager.Instance.StartDialogue(dialogoBlocoDeNotas);
                    });
                else
                    Debug.LogError("Celular não encontrado após rota_1_manha.", this);
            }

            return;
        }

        if (resultado == "quinta_despertador_snooze")
        {
            DataManager.instance.dialogoManhaQuartoConcluido = true;
            DataManager.instance.diaSemFaculdade = GameManager.instance.tempo.Dia;
            RotinaRobin.EncerrarCompromisso();
            GameManager.instance.tempo.DefinirHorario(10f);
            DialogueManager.Instance.StartDialogue(dialogoQuintaAcordou);
            return;
        }

        if (resultado == EscolhaAdiarDespertador || resultado == "terca_despertador_snooze")
        {
            DataManager.instance.dialogoManhaQuartoConcluido = true;
            if (GameManager.instance.tempo.Dia == 1)
                DataManager.instance.adiouDespertadorNoPrimeiroDia = true;

            GameManager.instance.tempo.DefinirHorario(8f);
            RotinaRobin.IniciarCompromisso();

            // Na terça, o Ink já inclui a rota atrasada e o preparo para a faculdade.
            if (resultado == "terca_despertador_snooze")
            {
                DialogueMetro.IrAoMetroAtrasado(cenaEstacao);
                return;
            }

            DialogueManager.Instance.StartDialogue(
                dialogoPreparo, _ => DialogueMetro.IrAoMetroAtrasado(cenaEstacao));
        }
    }

    private void AoEscolherDespertador(string resultado)
    {
        PararDespertador();
        if (GameManager.instance.tempo.Dia == 1)
            DataManager.instance.adiouDespertadorNoPrimeiroDia = resultado == EscolhaAdiarDespertador;

        if (resultado == EscolhaAdiarDespertador || resultado == "terca_despertador_snooze")
            GameManager.instance.tempo.DefinirHorario(8f);
    }

    private void PararDespertador()
    {
        if (despertador != null)
            despertador.Stop();
    }
}
