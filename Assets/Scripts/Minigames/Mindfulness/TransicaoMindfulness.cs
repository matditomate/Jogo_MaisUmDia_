
using System.Collections;
using UnityEngine;

public class TransicaoMindfulness : MonoBehaviour
{
    [Header("Referencias")]

    [SerializeField]
    private CanvasGroup painelInicial;

    [SerializeField]
    private OndaMindfulnessUI onda;

    [SerializeField]
    private PercursoMindfulnessUI percurso;

    [Header("Configuracoes")]

    [SerializeField, Min(0.1f)]
    private float duracaoTransicao = 2.2f;

    private bool iniciou;

    private void OnEnable()
    {
        iniciou = false;

        if (painelInicial != null)
        {
            painelInicial.alpha = 1f;
            painelInicial.interactable = true;
            painelInicial.blocksRaycasts = true;
        }

        if (percurso != null)
        {
            percurso.gameObject.SetActive(false);
        }

        if (onda != null)
        {
            onda.RestaurarVisualInicial();
            onda.gameObject.SetActive(true);
        }
    }

    public void Iniciar()
    {
        if (!RotinaRobin.PodeIniciarMinigame())
        {
            return;
        }
        
        if (!Application.isPlaying || iniciou)
            return;

        if (!CooldownMinigames.PodeJogar(TipoMinigame.Mindfulness))
        {
            Debug.Log(
                "[MINDFULNESS] Minigame temporariamente indisponivel."
            );

            return;
        }

        if (painelInicial == null ||
            onda == null ||
            percurso == null)
        {
            Debug.LogError(
                "[MINDFULNESS] Referencias incompletas."
            );

            return;
        }

        iniciou = true;

        painelInicial.interactable = false;
        painelInicial.blocksRaycasts = false;

        StartCoroutine(ExecutarTransicao());
    }

    private IEnumerator ExecutarTransicao()
    {
        float tempo = 0f;

        float duracao = Mathf.Max(
            0.1f,
            duracaoTransicao
        );

        Color corDestino =
            percurso.ObterCorVisual(0f);

        while (tempo < duracao)
        {
            tempo += Time.unscaledDeltaTime;

            float progresso = Mathf.Clamp01(
                tempo / duracao
            );

            float suavizado = Mathf.SmoothStep(
                0f,
                1f,
                progresso
            );

            painelInicial.alpha =
                1f - suavizado;

            onda.DefinirTransicao(
                progresso,
                corDestino
            );

            yield return null;
        }

        painelInicial.alpha = 0f;

        onda.DefinirTransicao(
            1f,
            corDestino
        );

        // A onda original permanece ativa.

        percurso.UsarVisualExterno();

        percurso.gameObject.SetActive(true);

        percurso.IniciarPercurso();

        onda.IniciarVisualPartida(percurso);

        Debug.Log(
            "[MINDFULNESS] Partida iniciada."
        );
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }
}
