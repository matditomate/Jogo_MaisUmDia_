using UnityEngine;

public class DialogoQuartoRobin : MonoBehaviour
{
    private const string EscolhaAdiarDespertador = "despertador_snooze";

    [SerializeField] private string dialogoSonho = "sonho";
    [SerializeField] private GameObject telaPretaSonho;
    [SerializeField] private string dialogoManha = "1_segunda_6_quarto";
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
        int dia = GameManager.instance.tempo.Dia;
        if (dia == 1 && !DataManager.instance.dialogoManhaQuartoConcluido)
        {
            var dialogos = DialogueManager.Instance;
            if (dialogos == null)
            {
                Debug.LogError("DialogueManager não encontrado no quarto da Robin.", this);
                return;
            }

            MostrarTelaPreta(true);
            dialogos.StartDialogue(dialogoSonho, AoTerminarSonho);

            if (!dialogos.IsDialogueActive())
                MostrarTelaPreta(false);
        }
    }

    private void AoTerminarSonho(string resultado)
    {
        MostrarTelaPreta(false);

        if (!isActiveAndEnabled)
            return;

        if (despertador != null)
            despertador.Play();

        DialogueManager.Instance.StartDialogue(dialogoManha, AoTerminarDialogo, AoEscolherDespertador);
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

        if (resultado == "despertador_levantar" ||
            resultado == EscolhaAdiarDespertador)
        {
            DataManager.instance.dialogoManhaQuartoConcluido = true;
        }

        if (resultado == "despertador_levantar")
        {
            GameManager.instance.tempo.DefinirHorario(6f);

            RotinaRobin.IniciarManha();
        }

        if (resultado == EscolhaAdiarDespertador)
        {
            RotinaRobin.IniciarCompromisso();

            DialogueMetro.IrAoMetroAtrasado(cenaEstacao);
        }
    }

    private void AoEscolherDespertador(string resultado)
    {
        PararDespertador();
        if (resultado == EscolhaAdiarDespertador)
            GameManager.instance.tempo.DefinirHorario(8f);
    }

    private void PararDespertador()
    {
        if (despertador != null)
            despertador.Stop();
    }
}
