using System;
using System.Collections.Generic;
using UnityEngine;

public class BlocoDeNotasManager : MonoBehaviour
{
    public static BlocoDeNotasManager Instance { get; private set; }

    [Header("Configuração do Dia")]
    [SerializeField] private int diaAtual = 1;
    [SerializeField] private float intervaloVerificacaoNotificacao = 15f;

    [Header("Bloqueio de Notificação (Minijogos / Cutscenes)")]
    [Tooltip("Marque como true quando estiver dentro de um minijogo ou diálogo para segurar o banner.")]
    public bool bloquearNotificacoesTemporariamente = false;

    [Header("Catálogo de Missões")]
    public List<MissaoBlocoNotasData> missoes = new List<MissaoBlocoNotasData>();

    public event Action OnMissoesAlteradas;
    public event Action<string> OnNovaNotificacaoPronta;

    private readonly Queue<string> filaNotificacoes = new Queue<string>();
    private float temporizadorVerificacao;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        ConfigurarDia(diaAtual, false);
    }

    private void Update()
    {
        if (bloquearNotificacoesTemporariamente)
            return;

        temporizadorVerificacao += Time.deltaTime;
        if (temporizadorVerificacao >= intervaloVerificacaoNotificacao)
        {
            temporizadorVerificacao = 0f;
            VerificarENenfileirarNotificacoes();
        }
    }

    public void IniciarNovoDia(int novoDia)
    {
        diaAtual = novoDia;
        filaNotificacoes.Clear();
        ConfigurarDia(diaAtual, true);
    }

    private void ConfigurarDia(int dia, bool limparSelecaoAnterior)
    {
        foreach (var missao in missoes)
        {
            missao.jaNotificou = false;
            missao.concluidaHoje = false;

            if (limparSelecaoAnterior)
            {
                missao.notificarHoje = false;
            }
        }

        OnMissoesAlteradas?.Invoke();
    }

    public List<MissaoBlocoNotasData> ObterMissoesDisponiveisHoje()
    {
        List<MissaoBlocoNotasData> resultado = new List<MissaoBlocoNotasData>();
        foreach (var missao in missoes)
        {
            if (diaAtual == 1 && !missao.disponivelNoDia1)
                continue;

            resultado.Add(missao);
        }
        return resultado;
    }

    public void AlternarNotificacaoMissao(string idMissao)
    {
        MissaoBlocoNotasData missao = missoes.Find(m => m.id == idMissao);
        if (missao == null || missao.concluidaHoje)
            return;

        missao.notificarHoje = !missao.notificarHoje;

        if (!missao.notificarHoje)
        {
            missao.jaNotificou = false;
        }

        OnMissoesAlteradas?.Invoke();
    }

    public void AlternarConclusaoMissao(string idMissao)
    {
        MissaoBlocoNotasData missao = missoes.Find(m => m.id == idMissao);
        if (missao == null) return;

        missao.concluidaHoje = !missao.concluidaHoje;

        if (missao.concluidaHoje)
        {
            missao.notificarHoje = false;
            missao.jaNotificou = false;
        }

        OnMissoesAlteradas?.Invoke();
    }

    public void VerificarENenfileirarNotificacoes()
    {
        if (bloquearNotificacoesTemporariamente)
            return;

        foreach (var missao in missoes)
        {
            if (diaAtual == 1 && !missao.disponivelNoDia1)
                continue;

            if (missao.notificarHoje && !missao.jaNotificou && !missao.concluidaHoje)
            {
                missao.jaNotificou = true;
                string texto = string.IsNullOrWhiteSpace(missao.mensagemNotificacao)
                    ? $"Lembrete: {missao.nomeExibicao}"
                    : missao.mensagemNotificacao;

                filaNotificacoes.Enqueue(texto);
                OnNovaNotificacaoPronta?.Invoke(texto);
                OnMissoesAlteradas?.Invoke();

                break;
            }
        }
    }

    public bool TemNotificacaoNaFila()
    {
        return filaNotificacoes.Count > 0;
    }

    public string ConsumirProximaNotificacao()
    {
        return filaNotificacoes.Count > 0 ? filaNotificacoes.Dequeue() : string.Empty;
    }
}