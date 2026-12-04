
using UnityEngine;

[DisallowMultipleComponent]
public class BloqueioInteracoesMinigame : MonoBehaviour
{
    private static BloqueioInteracoesMinigame minigameAtual;

    public static bool HaMinigameAberto => minigameAtual != null;

    public static bool AnsiedadeEmAndamento =>
        minigameAtual != null && minigameAtual.GetComponent<RitmoSpawner>() != null;

    public static string NomeMinigameAtual =>
        minigameAtual != null ? minigameAtual.gameObject.name : "Nenhum";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ReiniciarEstado()
    {
        minigameAtual = null;
        CameraPanLateral.minigameAtivo = false;
    }

    private bool InterfaceValida()
    {
        return transform is RectTransform &&
               GetComponentInParent<Canvas>(true) != null;
    }

    public static bool TentarAbrir(
        GameObject canvas,
        TipoMinigame tipoMinigame)
    {
        if (AnsiedadeEmAndamento)
            return false;

        if (!RotinaRobin.PodeIniciarMinigame())
        {
            RotinaRobin.MostrarRecusaCompromisso();
            Debug.Log(
                "[ROTINA] Atividades opcionais indisponiveis."
            );

            return false;
        }

        if (!CooldownMinigames.PodeJogar(tipoMinigame))
        {
            int minutos =
                CooldownMinigames.MinutosRestantes(tipoMinigame);

            Debug.Log(
                $"[COOLDOWN] {tipoMinigame} indisponivel. " +
                $"Minutos restantes: {minutos}"
            );

            return false;
        }

        return TentarAbrir(canvas);
    }

    public static bool TentarAbrir(GameObject canvas)
    {
        if (canvas == null)
        {
            Debug.LogError("[MINIGAME] Interface nao configurada.");
            return false;
        }

        if (HaMinigameAberto)
        {
            Debug.Log("[MINIGAME] Abertura impedida. Minigame atual: "
                      + NomeMinigameAtual);
            return false;
        }

        if (CameraPanLateral.minigameAtivo)
        {
            Debug.LogWarning("[MINIGAME] Bloqueio antigo ainda ativo.");
            return false;
        }

        BloqueioInteracoesMinigame bloqueio =
            canvas.GetComponent<BloqueioInteracoesMinigame>();

        if (bloqueio == null)
        {
            Debug.LogError("[MINIGAME] Falta o componente de bloqueio em: "
                           + canvas.name);
            return false;
        }

        if (!bloqueio.enabled || !bloqueio.InterfaceValida())
        {
            Debug.LogError("[MINIGAME] Componente de bloqueio invalido em: "
                           + canvas.name);
            return false;
        }

        if (canvas.transform.parent != null &&
            !canvas.transform.parent.gameObject.activeInHierarchy)
        {
            Debug.LogError("[MINIGAME] O objeto pai esta desativado: "
                           + canvas.name);
            return false;
        }

        canvas.SetActive(true);

        return minigameAtual == bloqueio;
    }

    public void Fechar()
    {
        if (minigameAtual != this)
        {
            return;
        }

        gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        if (!InterfaceValida())
        {
            Debug.LogError("[MINIGAME] Bloqueio instalado no objeto errado: "
                           + gameObject.name);

            enabled = false;
            return;
        }

        bool ansiedade = GetComponent<RitmoSpawner>() != null;
        if (minigameAtual != null && minigameAtual != this)
        {
            if (!ansiedade)
            {
                Debug.LogWarning("[MINIGAME] Abertura impedida: "
                                 + gameObject.name);

                gameObject.SetActive(false);
                return;
            }

            BloqueioInteracoesMinigame anterior = minigameAtual;
            // Reserva a crise antes de fechar o outro jogo, para que o OnDisable
            // anterior não libere o bloqueio que agora pertence à ansiedade.
            minigameAtual = this;
            anterior.gameObject.SetActive(false);
        }

        minigameAtual = this;

        if (ansiedade)
        {
            // Mindfulness usa uma tela independente do celular e não reserva
            // o bloqueio global; fecha também essa atividade durante a crise.
            foreach (TransicaoMindfulness mindfulness in
                FindObjectsByType<TransicaoMindfulness>(FindObjectsSortMode.None))
            {
                mindfulness.gameObject.SetActive(false);
            }

            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }

        CameraPanLateral.minigameAtivo = true;

        Debug.Log("[MINIGAME] Aberto: " + gameObject.name);
        Debug.Log("[MINIGAME] Interacoes do cenario bloqueadas.");
    }

    private void OnDisable()
    {
        if (minigameAtual != this)
        {
            return;
        }

        minigameAtual = null;
        CameraPanLateral.minigameAtivo = false;

        Debug.Log("[MINIGAME] Fechado: " + gameObject.name);
        Debug.Log("[MINIGAME] Interacoes do cenario liberadas.");
    }
}
