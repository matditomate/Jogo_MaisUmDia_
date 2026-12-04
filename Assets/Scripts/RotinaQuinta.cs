using System;

public class RotinaQuinta
{
    private const int DiaQuinta = 4;
    private const int MinutosPorDia = 1440;

    private readonly GameManager jogo;
    private readonly DataManager dados;
    private bool aguardandoLiberacao;
    private bool tempoEstavaAtivoAntesDaEspera;

    public RotinaQuinta(GameManager jogo, DataManager dados)
    {
        this.jogo = jogo;
        this.dados = dados;
    }

    public void Atualizar()
    {
        if (!QuintaEmCasa())
        {
            RestaurarTempoAposEspera();
            return;
        }

        bool especialPendente = !dados.quintaCenaEspecialIniciada && jogo.tempo.Horas >= 15f;
        bool visitaPendente = dados.quintaCenaEspecialConcluida &&
            !dados.quintaVisitaIniciada && jogo.tempo.Horas >= 18f;
        if (!especialPendente && !visitaPendente)
        {
            RestaurarTempoAposEspera();
            return;
        }

        var dialogos = DialogueManager.Instance;
        if (dialogos == null || dialogos.IsDialogueActive() ||
            BloqueioInteracoesMinigame.HaMinigameAberto || CameraPanLateral.minigameAtivo)
        {
            // Conserva o horário do evento enquanto outra interação termina.
            if (!aguardandoLiberacao)
            {
                aguardandoLiberacao = true;
                tempoEstavaAtivoAntesDaEspera = jogo.tempo.Ativo;
                jogo.tempo.Pausar();
            }
            return;
        }

        RestaurarTempoAposEspera();
        if (especialPendente)
        {
            dados.quintaCenaEspecialIniciada = true;
            if (!IniciarDialogo("4_quinta_cena_especial", _ => dados.quintaCenaEspecialConcluida = true))
                dados.quintaCenaEspecialIniciada = false;
        }
        else if (visitaPendente)
        {
            dados.quintaVisitaIniciada = true;
            if (!IniciarDialogo("4_quinta_visita_soleil", AoTerminarVisita))
                dados.quintaVisitaIniciada = false;
        }
    }

    public bool TentarDescansarAteProximoEvento()
    {
        if (!QuintaEmCasa() || dados.quintaDesabafoConcluido)
            return false;

        // Antes de encerrar a quinta, dormir leva ao próximo evento daquele dia.
        AvancarAteHorario(dados.quintaCenaEspecialConcluida ? 18 : 15);
        Atualizar();
        return true;
    }

    private bool QuintaEmCasa()
    {
        return jogo.tempo.Dia == DiaQuinta && dados.diaSemFaculdade == DiaQuinta;
    }

    private void RestaurarTempoAposEspera()
    {
        if (!aguardandoLiberacao)
            return;

        aguardandoLiberacao = false;
        if (tempoEstavaAtivoAntesDaEspera)
            jogo.tempo.Retomar();
    }

    private bool IniciarDialogo(string nome, Action<string> aoTerminar)
    {
        var dialogos = DialogueManager.Instance;
        bool tempoEstavaAtivo = jogo.tempo.Ativo;
        bool terminou = false;
        jogo.tempo.Pausar();

        dialogos.StartDialogue(nome, resultado =>
        {
            terminou = true;
            aoTerminar(resultado);
            if (tempoEstavaAtivo)
                jogo.tempo.Retomar();
        });

        if (!terminou && !dialogos.IsDialogueActive())
        {
            if (tempoEstavaAtivo)
                jogo.tempo.Retomar();
            return false;
        }

        return true;
    }

    private void AoTerminarVisita(string resultado)
    {
        // O Ink encadeia a visita, o filme e 4_quinta_depois_desabafo até END.
        dados.quintaDesabafoConcluido = true;
        if (jogo.tempo.Horas > 22f)
            jogo.tempo.DefinirHorario(22f);
        else
            AvancarAteHorario(22);
    }

    private void AvancarAteHorario(int hora)
    {
        int destino = (jogo.tempo.Dia - 1) * MinutosPorDia + hora * 60;
        int minutos = destino - dados.totalMinutosDoJogo;
        if (minutos <= 0)
            return;

        dados.minutosFlutuantes = 0f;
        jogo.tempo.AvancarMinutos(minutos);
    }
}
