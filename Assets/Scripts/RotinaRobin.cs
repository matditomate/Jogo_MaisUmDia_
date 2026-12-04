using UnityEngine;

public static class RotinaRobin
{
    private const int MinutosPorDia = 1440;
    private const int HorarioSaida = 510; // 08:30

    private static bool monitorandoManha;
    private static bool avisoSaidaPendente;
    private static int limiteDaManha;

    public static bool BloqueioAtivo { get; private set; }

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ReiniciarEstado()
    {
        EncerrarCompromisso();
        limiteDaManha = 0;
    }

    public static void IniciarManha()
    {
        if (monitorandoManha || BloqueioAtivo)
            return;

        DataManager dados = DataManager.instance;

        if (dados == null)
        {
            Debug.LogError("[ROTINA] DataManager nao encontrado.");
            return;
        }

        int inicioDoDia =
            (dados.totalMinutosDoJogo / MinutosPorDia)
            * MinutosPorDia;

        limiteDaManha = inicioDoDia + HorarioSaida;

        monitorandoManha = true;

        GameManager.OnHorarioMudou -= VerificarHorario;
        GameManager.OnHorarioMudou += VerificarHorario;

        Debug.Log("[ROTINA] Rotina da manha iniciada.");

        VerificarHorario();
    }

    private static void VerificarHorario()
    {
        if (!monitorandoManha || BloqueioAtivo)
            return;

        DataManager dados = DataManager.instance;

        if (dados == null)
            return;

        if (dados.totalMinutosDoJogo >= limiteDaManha)
        {
            IniciarCompromisso();

            AvisarHorarioDeSaida();
        }
    }

    private static void AvisarHorarioDeSaida()
    {
        Debug.Log(
            "[ROTINA] 08:30! Robin precisa pegar o metro."
        );

        avisoSaidaPendente = true;
    }

    public static void Atualizar()
    {
        if (!avisoSaidaPendente || GameManager.instance == null)
            return;

        var dialogos = DialogueManager.Instance;
        if (dialogos == null || dialogos.IsDialogueActive() ||
            BloqueioInteracoesMinigame.HaMinigameAberto || CameraPanLateral.minigameAtivo)
            return;

        avisoSaidaPendente = false;
        string dialogo = GameManager.instance.tempo.Dia == 2
            ? "2_terca_hora_faculdade"
            : "recusa_compromisso";
        dialogos.StartDialogue(dialogo);
    }

    public static void MostrarRecusaCompromisso()
    {
        var dialogos = DialogueManager.Instance;
        if (!BloqueioAtivo || dialogos == null || dialogos.IsDialogueActive() ||
            BloqueioInteracoesMinigame.HaMinigameAberto || CameraPanLateral.minigameAtivo)
            return;

        avisoSaidaPendente = false;
        dialogos.StartDialogue("recusa_compromisso");
    }

    public static bool PodeIniciarMinigame()
    {
        return !BloqueioAtivo;
    }

    public static void IniciarCompromisso()
    {
        monitorandoManha = false;
        avisoSaidaPendente = false;
        BloqueioAtivo = true;

        GameManager.OnHorarioMudou -= VerificarHorario;

        Debug.Log("[ROTINA] Minigames opcionais bloqueados.");
    }

    public static void EncerrarCompromisso()
    {
        monitorandoManha = false;
        avisoSaidaPendente = false;
        BloqueioAtivo = false;

        GameManager.OnHorarioMudou -= VerificarHorario;
    }
}
