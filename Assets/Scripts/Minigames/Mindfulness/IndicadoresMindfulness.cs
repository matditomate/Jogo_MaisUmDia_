
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class IndicadoresMindfulness : MonoBehaviour
{
    [Header("Referencias")]

    [SerializeField]
    private PercursoMindfulnessUI percurso;

    [SerializeField]
    private TMP_Text textoConcentracao;

    [SerializeField]
    private TMP_Text textoTempo;

    [SerializeField]
    private Image preenchimentoConcentracao;

    [Header("Cores")]

    [SerializeField]
    private Color corFoco =
        new Color32(101, 229, 184, 255);

    [SerializeField]
    private Color corAlerta =
        new Color32(237, 177, 68, 255);

    [SerializeField]
    private Color corPerigo =
        new Color32(242, 46, 56, 255);

    private const float IntervaloAtualizacao = 0.1f;

    private float proximaAtualizacao;

    private int ultimoPercentual = -1;
    private int ultimoTempo = -1;

    private bool estavaJogando;

    private void OnEnable()
    {
        proximaAtualizacao = 0f;

        ultimoPercentual = -1;
        ultimoTempo = -1;

        estavaJogando = false;
    }

    private void LateUpdate()
    {
        if (!Application.isPlaying || percurso == null)
            return;

        bool terminouAgora =
            estavaJogando && !percurso.Jogando;

        if (!percurso.Jogando &&
            !terminouAgora &&
            ultimoPercentual >= 0)
        {
            return;
        }

        if (!terminouAgora &&
            Time.unscaledTime < proximaAtualizacao)
        {
            return;
        }

        proximaAtualizacao =
            Time.unscaledTime + IntervaloAtualizacao;

        estavaJogando = percurso.Jogando;

        AtualizarConcentracao();
        AtualizarTempo();
    }

    private void AtualizarConcentracao()
    {
        float concentracao =
            Mathf.Clamp01(percurso.Concentracao);

        int percentual = Mathf.Clamp(
            Mathf.FloorToInt(
                concentracao * 100f + 0.0001f
            ),
            0,
            100
        );

        if (percentual == ultimoPercentual)
            return;

        ultimoPercentual = percentual;

        float valor = percentual / 100f;

        Color cor = ObterCor(valor);

        if (textoConcentracao != null)
        {
            textoConcentracao.SetText(
                "{0:0}%",
                percentual
            );

            textoConcentracao.color = cor;
        }

        if (preenchimentoConcentracao != null)
        {
            RectTransform rt =
                preenchimentoConcentracao.rectTransform;

            rt.anchorMax = new Vector2(
                valor,
                1f
            );

            preenchimentoConcentracao.color = cor;
        }
    }

    private void AtualizarTempo()
    {
        int decimos = Mathf.Max(
            0,
            Mathf.CeilToInt(
                percurso.TempoRestante * 10f
            )
        );

        if (decimos == ultimoTempo)
            return;

        ultimoTempo = decimos;

        if (textoTempo != null)
        {
            textoTempo.SetText(
                "{0:1}s",
                decimos / 10f
            );
        }
    }

    private Color ObterCor(float concentracao)
    {
        float desvio = 1f - concentracao;

        if (desvio < 0.5f)
        {
            return Color.Lerp(
                corFoco,
                corAlerta,
                desvio * 2f
            );
        }

        return Color.Lerp(
            corAlerta,
            corPerigo,
            (desvio - 0.5f) * 2f
        );
    }
}
