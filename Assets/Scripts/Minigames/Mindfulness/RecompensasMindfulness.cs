
using UnityEngine;

[DisallowMultipleComponent]
public class RecompensasMindfulness : MonoBehaviour
{
    [Header("Referencias")]

    [SerializeField]
    private PercursoMindfulnessUI percurso;

    [Header("Recompensas por Vitoria")]

    [SerializeField, Range(0, 10)]
    private int reducaoAnsiedade = 2;

    [SerializeField, Range(0, 10)]
    private int ganhoEnergia = 1;

    [Header("Cooldown")]

    [SerializeField, Min(1)]
    private int minutosCooldown = 120;

    private void OnEnable()
    {
        if (percurso != null)
        {
            percurso.PartidaFinalizada +=
                AplicarRecompensas;
        }
    }

    private void OnDisable()
    {
        if (percurso != null)
        {
            percurso.PartidaFinalizada -=
                AplicarRecompensas;
        }
    }

    private void AplicarRecompensas(
        PercursoMindfulnessUI.ResultadoPartida resultado)
    {
        if (!Application.isPlaying)
            return;

        if (resultado !=
            PercursoMindfulnessUI.ResultadoPartida.Vitoria)
        {
            return;
        }

        GameManager gm = GameManager.instance;

        if (gm == null || gm.statusRobin == null)
        {
            Debug.LogError(
                "[MINDFULNESS] GameManager nao encontrado."
            );

            return;
        }

        // Registra o cooldown antes de conceder
        // as recompensas, evitando duplicacoes.

        bool autorizado =
            CooldownMinigames.TentarRegistrarVitoria(
                TipoMinigame.Mindfulness,
                minutosCooldown
            );

        if (!autorizado)
        {
            Debug.LogWarning(
                "[MINDFULNESS] Recompensa bloqueada."
            );

            return;
        }

        gm.statusRobin.AlterarAnsiedade(
            -reducaoAnsiedade
        );

        gm.statusRobin.AlterarEnergia(
            ganhoEnergia
        );

        Debug.Log(
            "[MINDFULNESS] Recompensas aplicadas."
        );
    }
}
