
using UnityEngine;
using TMPro;

public class ResultadoMindfulness : MonoBehaviour
{
    [Header("Referencias")]

    [SerializeField]
    private PercursoMindfulnessUI percurso;

    [SerializeField]
    private GameObject painelResultado;

    [SerializeField]
    private TMP_Text tituloResultado;

    [SerializeField]
    private TMP_Text subtituloResultado;

    [SerializeField]
    private TMP_Text descricaoResultado;

    [SerializeField]
    private TMP_Text textoConcentracaoFinal;

    [SerializeField]
    private TMP_Text textoBotaoTentarNovamente;

    [SerializeField]
    private GameObject botaoTentarNovamente;

    [Header("Cores")]

    [SerializeField]
    private Color corVitoria =
        new Color32(101, 229, 184, 255);

    [SerializeField]
    private Color corFocoIncompleto =
        new Color32(237, 177, 68, 255);

    [SerializeField]
    private Color corFocoPerdido =
        new Color32(242, 46, 56, 255);

    private void OnEnable()
    {
        if (painelResultado != null)
        {
            painelResultado.SetActive(false);
        }

        if (percurso != null)
        {
            percurso.PartidaFinalizada +=
                MostrarResultado;
        }
    }

    private void OnDisable()
    {
        if (percurso != null)
        {
            percurso.PartidaFinalizada -=
                MostrarResultado;
        }
    }

    private void MostrarResultado(
        PercursoMindfulnessUI.ResultadoPartida resultado)
    {
        if (!Application.isPlaying ||
            painelResultado == null ||
            percurso == null)
        {
            return;
        }

        string titulo;
        string subtitulo;
        string descricao;
        string textoBotao;

        Color corResultado;

        switch (resultado)
        {
            case PercursoMindfulnessUI
                .ResultadoPartida.Vitoria:

                titulo = "MENTE EM PAZ";

                subtitulo = "Sessão concluída";

                descricao =
                    "Você conseguiu retornar ao momento presente.";

                textoBotao =
                    "PRATICAR NOVAMENTE";

                corResultado = corVitoria;

                break;

            case PercursoMindfulnessUI
                .ResultadoPartida.FocoIncompleto:

                titulo = "CONTINUE PRATICANDO";

                subtitulo = "Foco incompleto";

                descricao =
                    "Cada tentativa é uma oportunidade de recomeçar.";

                textoBotao =
                    "TENTAR NOVAMENTE";

                corResultado = corFocoIncompleto;

                break;

            case PercursoMindfulnessUI
                .ResultadoPartida.FocoPerdido:

                titulo = "FOCO PERDIDO";

                subtitulo = "Sessão interrompida";

                descricao =
                    "Distrações acontecem. Tente novamente.";

                textoBotao =
                    "TENTAR NOVAMENTE";

                corResultado = corFocoPerdido;

                break;

            default:
                return;
        }

        int percentual = Mathf.Clamp(
            Mathf.FloorToInt(
                percurso.ConcentracaoFinal *
                100f + 0.0001f
            ),
            0,
            100
        );

        if (tituloResultado != null)
        {
            tituloResultado.text = titulo;
            tituloResultado.color = corResultado;
        }

        if (subtituloResultado != null)
        {
            subtituloResultado.text = subtitulo;
        }

        if (descricaoResultado != null)
        {
            descricaoResultado.text = descricao;
        }

        if (textoConcentracaoFinal != null)
        {
            textoConcentracaoFinal.SetText(
                "{0:0}%",
                percentual
            );

            textoConcentracaoFinal.color =
                corResultado;
        }

        if (textoBotaoTentarNovamente != null)
        {
            textoBotaoTentarNovamente.text =
                textoBotao;
        }

        bool venceu = resultado == PercursoMindfulnessUI.ResultadoPartida.Vitoria;

        if (botaoTentarNovamente != null)
        {
            botaoTentarNovamente.SetActive(!venceu);
        }

        painelResultado.SetActive(true);
    }

    public void TentarNovamente()
    {
        if (!RotinaRobin.PodeIniciarMinigame())
        {
            return;
        }

        if (!CooldownMinigames.PodeJogar(TipoMinigame.Mindfulness))
        {
            return;
        }

        if (percurso != null && percurso.ResultadoAtual == PercursoMindfulnessUI.ResultadoPartida.Vitoria)
        {
            return;
        }

        if (!Application.isPlaying ||
            percurso == null ||
            painelResultado == null ||
            !painelResultado.activeInHierarchy ||
            !percurso.isActiveAndEnabled ||
            percurso.Jogando)
        {
            return;
        }

        painelResultado.SetActive(false);

        percurso.IniciarPercurso();
    }


}
