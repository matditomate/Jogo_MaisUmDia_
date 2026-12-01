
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
                "[MINDFULNESS] GameManager ou StatusRobin nao encontrado."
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
