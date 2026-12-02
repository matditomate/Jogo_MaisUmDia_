using UnityEngine;

public static class RotinaRobin
{
    private const int MinutosPorDia = 1440;
    private const int HorarioSaida = 510; // 08:30

    private static bool monitorandoManha;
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

        // TODO: Adicionar o dialogo Ink de Robin.
        // Caso exista um minigame ou dialogo em andamento,
        // aguardar seu encerramento antes de exibir o aviso.
    }

    public static bool PodeIniciarMinigame()
    {
        return !BloqueioAtivo;
    }

    public static void IniciarCompromisso()
    {
        monitorandoManha = false;
        BloqueioAtivo = true;

        GameManager.OnHorarioMudou -= VerificarHorario;

        Debug.Log("[ROTINA] Minigames opcionais bloqueados.");
    }

    public static void EncerrarCompromisso()
    {
        monitorandoManha = false;
        BloqueioAtivo = false;

        GameManager.OnHorarioMudou -= VerificarHorario;
    }
}