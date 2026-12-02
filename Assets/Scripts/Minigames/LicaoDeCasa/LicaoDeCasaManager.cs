
using UnityEngine;
using TMPro;

public class LicaoDeCasaManager : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private EstudoSpawner estudoSpawner;
    [SerializeField] private DispersaoSpawner dispersaoSpawner;
    [SerializeField] private TriggerLicaoDeCasa scriptTrigger;

    [Header("Interface (Opcional)")]
    [SerializeField] private TMP_Text textoStatus;
    [SerializeField] private TMP_Text textoProgresso;

    public bool MinigameAtivo { get; private set; }

    public bool EstudosPausados
    {
        get
        {
            return dispersaoSpawner != null &&
                   dispersaoSpawner.TotalDeBolas > 0;
        }
    }

    private void OnEnable()
    {
        if (estudoSpawner == null ||
            dispersaoSpawner == null ||
            scriptTrigger == null)
        {
            Debug.LogError("Configure as referências do minijogo!");
            return;
        }

        MinigameAtivo = true;

        Canvas.ForceUpdateCanvases();

        dispersaoSpawner.Iniciar(this);
        estudoSpawner.Iniciar(this);

        AtualizarEstado();
    }

    private void OnDisable()
    {
        MinigameAtivo = false;
    }

    private void Update()
    {
        if (!MinigameAtivo) return;

        float delta = Time.unscaledDeltaTime;

        // As distrações continuam funcionando normalmente
        dispersaoSpawner.Avancar(delta);

        AtualizarEstado();

        if (!MinigameAtivo) return;

        // Os estudos só avançam quando não há distrações
        if (!EstudosPausados)
        {
            estudoSpawner.Avancar(delta);
        }
    }

    public void AtualizarEstado()
    {
        if (!MinigameAtivo) return;

        estudoSpawner.DefinirPausa(EstudosPausados);

        if (textoStatus != null)
        {
            textoStatus.text = EstudosPausados
                ? "Elimine as distrações!"
                : "Digite o conteúdo do primeiro balão!";
        }

        if (textoProgresso != null)
        {
            textoProgresso.text =
                estudoSpawner.TotalConcluidos + "/" +
                estudoSpawner.TotalPalavras;
        }

        // DERROTA: muitas distrações na tela
        if (dispersaoSpawner.LimiteAtingido)
        {
            FinalizarMinigame(false);
            return;
        }

        // VITÓRIA: todas as palavras digitadas
        // e nenhuma distração restante
        if (estudoSpawner.Finalizado && !EstudosPausados)
        {
            FinalizarMinigame(true);
        }
    }

    private void FinalizarMinigame(bool venceu)
    {
        if (!MinigameAtivo) return;

        MinigameAtivo = false;
        estudoSpawner.DefinirPausa(true);

        if (venceu)
        {
            Debug.Log("VITÓRIA! Lição de casa concluída!");

            TriggerLicaoDeCasa.minigameBloqueado = true;

            if (GameManager.instance != null)
            {
                GameManager.instance.statusRobin.AlterarEnergia(3);
                GameManager.instance.statusRobin.AlterarAnsiedade(2);
                GameManager.instance.statusRobin.AlterarProgresso(-3);
            }
        }
        else
        {
            Debug.Log("DERROTA! Muitas distrações na tela!");

            if (GameManager.instance != null)
            {
                GameManager.instance.statusRobin.AlterarEnergia(3);
                GameManager.instance.statusRobin.AlterarAnsiedade(-2);
                GameManager.instance.statusRobin.AlterarProgresso(3);
            }
        }

        scriptTrigger.FecharPanel();
    }
}