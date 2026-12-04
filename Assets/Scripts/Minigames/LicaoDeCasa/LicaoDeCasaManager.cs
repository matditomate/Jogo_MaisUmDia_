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

    [Header("Telas de Resultado")]
    [SerializeField] private GameObject painelVitoria;
    [SerializeField] private GameObject painelDerrota;

    [Header("Interface do Minigame")]
    [SerializeField] private GameObject painelEstudos;
    [SerializeField] private GameObject areaDispersao;
    [SerializeField] private GameObject botaoFechar;

    [Header("Sons do Minigame")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip somGanhou;
    [SerializeField] private AudioClip somPerdeu;

    [Header("Cooldown")]

    [SerializeField]
    private bool bloquearVitoriaAteProximoDia = true;

    [SerializeField, Min(1)]
    private int minutosCooldownVitoria = 180;

    [SerializeField, Min(1)]
    private int minutosCooldownDerrota = 120;
    public bool MinigameAtivo { get; private set; }
    private bool derrotaPendente = false;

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
        derrotaPendente = false;
        PrepararPartida();
    }

    private void PrepararPartida()
    {
        if (estudoSpawner == null ||
            dispersaoSpawner == null ||
            scriptTrigger == null)
        {
            Debug.LogError(
                "Configure as referências do minigame!"
            );

            return;
        }

        // Esconde as telas de resultado
        if (painelVitoria != null)
            painelVitoria.SetActive(false);

        if (painelDerrota != null)
            painelDerrota.SetActive(false);

        // Restaura a interface do minigame
        if (painelEstudos != null)
            painelEstudos.SetActive(true);

        if (areaDispersao != null)
            areaDispersao.SetActive(true);

        if (botaoFechar != null)
            botaoFechar.SetActive(true);

        MinigameAtivo = true;

        Canvas.ForceUpdateCanvases();

        // Reinicia as distrações
        dispersaoSpawner.Iniciar(this);

        // Reinicia os balões e a digitação
        estudoSpawner.Iniciar(this);

        AtualizarEstado();
    }

    private void OnDisable()
    {
        MinigameAtivo = false;

        if (Application.isPlaying &&
            GameManager.instance != null)
        {
            RegistrarCooldownDerrota();
        }

        if (audioSource != null)
            audioSource.Stop();
    }

    private void Update()
    {
        if (!MinigameAtivo) return;

        float delta = Time.unscaledDeltaTime;

        dispersaoSpawner.Avancar(delta);

        AtualizarEstado();

        if (!MinigameAtivo) return;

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

    public void TentarNovamente()
    {
        // Só permite tentar novamente após uma derrota
        if (!derrotaPendente || MinigameAtivo)
            return;

        // Cancela o cooldown pendente
        derrotaPendente = false;

        // Interrompe o som de derrota
        if (audioSource != null)
            audioSource.Stop();

        // Reinicia toda a partida
        PrepararPartida();

        // Volta a tocar o som de fundo
        if (MinigameAtivo &&
            scriptTrigger.somEstudos != null &&
            GameManager.instance != null &&
            GameManager.instance.som != null)
        {
            GameManager.instance.som.TocarLooping(
                scriptTrigger.somEstudos
            );
        }

        Debug.Log("[ESTUDOS] Minigame reiniciado!");
    }
    
    private void FinalizarMinigame(bool venceu)
    {
        if (!MinigameAtivo)
            return;

        MinigameAtivo = false;

        estudoSpawner.DefinirPausa(true);

        // somente em caso de vitória
        if (venceu)
        {
            bool registrado;

            if (bloquearVitoriaAteProximoDia)
            {
                registrado =
                    CooldownMinigames.TentarRegistrarAteProximoDia(
                        TipoMinigame.LicaoDeCasa
                    );
            }
            else
            {
                registrado =
                    CooldownMinigames.TentarRegistrarConclusao(
                        TipoMinigame.LicaoDeCasa,
                        minutosCooldownVitoria
                    );
            }

            if (!registrado)
            {
                Debug.LogWarning(
                    "[ESTUDOS] Conclusao nao autorizada."
                );

                scriptTrigger.FecharPanel();
                return;
            }

            derrotaPendente = false;
        }
        else
        {
            // antes de registrar o cooldown
            derrotaPendente = true;
        }

        // Interrompe o som de fundo
        if (scriptTrigger.somEstudos != null &&
            GameManager.instance != null &&
            GameManager.instance.som != null)
        {
            GameManager.instance.som.PararLooping();
        }

        if (audioSource != null)
            audioSource.Stop();

        // Esconde os elementos da partida
        if (painelEstudos != null)
            painelEstudos.SetActive(false);

        if (areaDispersao != null)
            areaDispersao.SetActive(false);

        if (botaoFechar != null)
            botaoFechar.SetActive(false);

        if (venceu)
        {
            Debug.Log("VITÓRIA! Lição de casa concluída!");

            if (GameManager.instance != null)
            {
                GameManager.instance.statusRobin.AlterarEnergia(-3);
                GameManager.instance.statusRobin.AlterarAnsiedade(-2);
                GameManager.instance.statusRobin.AlterarProgresso(2);
            }

            if (painelVitoria != null)
            {
                painelVitoria.SetActive(true);
            }
            else
            {
                Debug.LogWarning(
                    "[ESTUDOS] Painel de vitória não configurado."
                );

                VoltarParaJogo();
                return;
            }

            if (audioSource != null && somGanhou != null)
            {
                audioSource.PlayOneShot(somGanhou);
            }
        }
        else
        {
            Debug.Log("DERROTA! Muitas distrações na tela!");

            if (GameManager.instance != null)
            {
                GameManager.instance.statusRobin.AlterarEnergia(-2);
                GameManager.instance.statusRobin.AlterarAnsiedade(1);
            }

            if (painelDerrota != null)
            {
                painelDerrota.SetActive(true);
            }
            else
            {
                Debug.LogWarning(
                    "[ESTUDOS] Painel de derrota não configurado."
                );

                VoltarParaJogo();
                return;
            }

            if (audioSource != null && somPerdeu != null)
            {
                audioSource.PlayOneShot(somPerdeu);
            }
        }
    }

    private void RegistrarCooldownDerrota()
    {
        if (!derrotaPendente)
            return;

        derrotaPendente = false;

        bool registrado =
            CooldownMinigames.TentarRegistrarConclusao(
                TipoMinigame.LicaoDeCasa,
                minutosCooldownDerrota
            );

        if (!registrado)
        {
            Debug.LogWarning(
                "[ESTUDOS] Não foi possível registrar o cooldown de derrota."
            );
        }
    }

    public void VoltarParaJogo()
    {
        RegistrarCooldownDerrota();

        if (painelVitoria != null)
            painelVitoria.SetActive(false);

        if (painelDerrota != null)
            painelDerrota.SetActive(false);

        if (audioSource != null)
            audioSource.Stop();

        if (scriptTrigger != null)
            scriptTrigger.FecharPanel();
    }
}