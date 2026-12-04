
using System.Collections.Generic;
using UnityEngine;

public enum TipoMinigame
{
    Mindfulness,
    Cozinhar,
    VarrerCasa,
    LavarLouca,
    RegarPlantas,
    LicaoDeCasa,
    AlimentarCafe
}

public static class CooldownMinigames
{
    private const int MinutosPorDia = 1440;

    private static readonly Dictionary<TipoMinigame, int>
        horariosLiberacao =
            new Dictionary<TipoMinigame, int>();

    private static readonly Dictionary<TipoMinigame, int>
        liberacoesDiarias =
            new Dictionary<TipoMinigame, int>();

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ReiniciarEstado()
    {
        horariosLiberacao.Clear();
        liberacoesDiarias.Clear();
    }

    private static DataManager ObterDados()
    {
        if (GameManager.instance == null)
            return null;

        return GameManager.instance
            .GetComponent<DataManager>();
    }

    public static int MinutosRestantes(
        TipoMinigame minigame)
    {
        DataManager dados = ObterDados();

        if (dados == null)
            return -1;

        if (liberacoesDiarias.TryGetValue(
            minigame,
            out int liberacaoDiaria))
        {
            return Mathf.Max(
                0,
                liberacaoDiaria -
                dados.totalMinutosDoJogo
            );
        }

        if (horariosLiberacao.TryGetValue(
            minigame,
            out int liberacao))
        {
            return Mathf.Max(
                0,
                liberacao -
                dados.totalMinutosCooldown
            );
        }

        return 0;
    }

    public static bool PodeJogar(
        TipoMinigame minigame)
    {
        return MinutosRestantes(minigame) == 0;
    }

    public static bool TentarRegistrarVitoria(
        TipoMinigame minigame,
        int minutosCooldown)
    {
        return TentarRegistrarConclusao(
            minigame,
            minutosCooldown
        );
    }

    public static bool TentarRegistrarConclusao(
        TipoMinigame minigame,
        int minutosCooldown)
    {
        if (!Application.isPlaying ||
            minutosCooldown <= 0)
        {
            return false;
        }

        DataManager dados = ObterDados();

        if (dados == null || !PodeJogar(minigame))
            return false;

        Liberar(minigame);

        horariosLiberacao[minigame] =
            dados.totalMinutosCooldown +
            minutosCooldown;

        Debug.Log(
            $"[COOLDOWN] {minigame} bloqueado " +
            $"por {minutosCooldown} minutos do jogo."
        );

        return true;
    }

    public static bool TentarRegistrarAteProximoDia(
        TipoMinigame minigame)
    {
        if (!Application.isPlaying)
            return false;

        DataManager dados = ObterDados();

        if (dados == null || !PodeJogar(minigame))
            return false;

        int diaAtual =
            dados.totalMinutosDoJogo / MinutosPorDia;

        Liberar(minigame);

        liberacoesDiarias[minigame] =
            (diaAtual + 1) * MinutosPorDia;

        Debug.Log(
            $"[COOLDOWN] {minigame} bloqueado " +
            "ate o proximo dia."
        );

        return true;
    }

    public static void Liberar(
        TipoMinigame minigame)
    {
        horariosLiberacao.Remove(minigame);
        liberacoesDiarias.Remove(minigame);
    }
}
