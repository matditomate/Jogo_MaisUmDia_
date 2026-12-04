using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ProgressoVarrerCasa : MonoBehaviour
{
    [SerializeField] private Image preenchimentoBarra;
    [SerializeField] private TMP_Text textoProgresso;
    [SerializeField] private float tempoSuavizacao = 0.4f;

    private float progressoAtual = 0f;
    private float progressoAlvo = 0f;
    private float velocidade = 0f;

    private void OnEnable()
    {
        progressoAtual = 0f;
        progressoAlvo = 0f;
        velocidade = 0f;

        AtualizarVisual();
    }

    private void Update()
    {
        progressoAtual = Mathf.SmoothDamp(
            progressoAtual,
            progressoAlvo,
            ref velocidade,
            tempoSuavizacao,
            Mathf.Infinity,
            Time.unscaledDeltaTime
        );

        if (Mathf.Abs(progressoAtual - progressoAlvo) < 0.001f)
        {
            progressoAtual = progressoAlvo;
        }

        AtualizarVisual();
    }

    public void AdicionarProgresso(float porcentagem)
    {
        progressoAlvo = Mathf.Clamp01(
            progressoAlvo + porcentagem / 100f
        );
    }

    private void AtualizarVisual()
    {
        if (preenchimentoBarra != null)
        {
            RectTransform barra = preenchimentoBarra.rectTransform;

            barra.anchorMin = new Vector2(0f, 0f);
            barra.anchorMax = new Vector2(
                Mathf.Clamp01(progressoAtual), 1f
            );

            barra.offsetMin = Vector2.zero;
            barra.offsetMax = Vector2.zero;

            preenchimentoBarra.enabled = progressoAtual > 0.001f;
        }

        if (textoProgresso != null)
        {
            textoProgresso.text =
                Mathf.RoundToInt(progressoAtual * 100f) + "%";
        }
    }

    [ContextMenu("TESTE - Adicionar 10%")]
    private void TestarProgresso()
    {
        AdicionarProgresso(10f);
    }
}
