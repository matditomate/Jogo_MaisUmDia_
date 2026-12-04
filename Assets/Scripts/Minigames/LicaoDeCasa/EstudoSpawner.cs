
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EstudoSpawner : MonoBehaviour
{
    [Header("Prefabs e UI")]
    [SerializeField] private BalaoEstudo prefabBalao;
    [SerializeField] private RectTransform painelAreaEstudo;
    [SerializeField] private TMP_InputField campoDigitacao;

    [Header("Configurações dos balões")]
    [SerializeField] private float intervalo = 1.5f;
    [SerializeField] private int maxBaloes = 3;
    [SerializeField] private float alturaBalao = 70f;
    [SerializeField] private float espacamento = 12f;
    [SerializeField] private float velocidade = 250f;

    [Header("Conteúdo da lição")]
    [SerializeField] private string[] palavrasEstudo =
    {
        "design",
        "perspectiva",
        "elemento",
        "cor",
        "espaçamento",
        "hierarquia",
        "visual",
        "leitura",
        "contraste",
        "espaço",
        "dimensão",
        "paleta",
        "renderização",
        "colorir",
        "modelagem",
    };

    private List<BalaoEstudo> baloesAtivos =
        new List<BalaoEstudo>();

    private LicaoDeCasaManager manager;

    private int indicePalavra;
    private float cronometro;
    private bool pausado;

    private string textoPreservado = "";

    public int TotalPalavras => palavrasEstudo.Length;

    public int TotalConcluidos =>
        indicePalavra - baloesAtivos.Count;

    public bool Finalizado =>
        indicePalavra >= palavrasEstudo.Length &&
        baloesAtivos.Count == 0;

    public void Iniciar(LicaoDeCasaManager controlador)
    {
        manager = controlador;

        LimparBaloes();

        indicePalavra = 0;
        cronometro = 0f;
        pausado = false;
        textoPreservado = "";

        campoDigitacao.SetTextWithoutNotify("");
        campoDigitacao.interactable = true;

        campoDigitacao.onValueChanged.RemoveListener(VerificarTexto);
        campoDigitacao.onValueChanged.AddListener(VerificarTexto);

        CriarBalao();

        campoDigitacao.ActivateInputField();
    }

    private void OnDisable()
    {
        if (campoDigitacao != null)
        {
            campoDigitacao.onValueChanged.RemoveListener(VerificarTexto);
        }
    }

    public void Avancar(float delta)
    {
        if (pausado) return;

        // Geração de novos balões
        if (indicePalavra < palavrasEstudo.Length &&
            baloesAtivos.Count < Mathf.Max(1, maxBaloes))
        {
            cronometro += delta;

            if (cronometro >= intervalo)
            {
                cronometro = 0f;
                CriarBalao();
            }
        }

        // Movimentação dos balões existentes
        for (int i = 0; i < baloesAtivos.Count; i++)
        {
            baloesAtivos[i].MoverPara(
                CalcularPosicao(i),
                velocidade,
                delta
            );
        }
    }

    private void CriarBalao()
    {
        if (indicePalavra >= palavrasEstudo.Length) return;

        BalaoEstudo novoBalao = Instantiate(
            prefabBalao,
            painelAreaEstudo
        );

        RectTransform rect = novoBalao.Rect;

        // Posicionamento a partir do topo do painel
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.localScale = Vector3.one;

        Vector2 destino = CalcularPosicao(baloesAtivos.Count);

        // O balão entra suavemente pela direita,
        // permanecendo dentro da região de estudos
        float entradaX = Mathf.Max(
            0f,
            (painelAreaEstudo.rect.width - rect.rect.width) / 2f - 8f
        );

        rect.anchoredPosition = destino + new Vector2(entradaX, 0f);

        novoBalao.Configurar(palavrasEstudo[indicePalavra]);

        baloesAtivos.Add(novoBalao);

        indicePalavra++;
    }

    private Vector2 CalcularPosicao(int indice)
    {
        float y = -(alturaBalao / 2f) -
                  indice * (alturaBalao + espacamento);

        return new Vector2(0f, y);
    }

    private void VerificarTexto(string textoDigitado)
    {
        if (manager == null || !manager.MinigameAtivo) return;

        // Impede a digitação durante uma distração
        if (pausado || manager.EstudosPausados)
        {
            campoDigitacao.SetTextWithoutNotify(textoPreservado);
            return;
        }

        textoPreservado = textoDigitado;

        if (baloesAtivos.Count == 0) return;

        BalaoEstudo balaoAtual = baloesAtivos[0];

        // Compara exatamente o texto digitado
        if (string.Equals(
            textoDigitado,
            balaoAtual.Palavra,
            StringComparison.Ordinal))
        {
            baloesAtivos.RemoveAt(0);

            balaoAtual.gameObject.SetActive(false);
            Destroy(balaoAtual.gameObject);

            textoPreservado = "";
            campoDigitacao.SetTextWithoutNotify("");

            manager.AtualizarEstado();

            if (manager.MinigameAtivo && !pausado)
            {
                campoDigitacao.ActivateInputField();
            }
        }
    }

    public void DefinirPausa(bool devePausar)
    {
        if (pausado == devePausar) return;

        pausado = devePausar;

        if (pausado)
        {
            // Guarda o texto antes de bloquear o campo
            textoPreservado = campoDigitacao.text;

            campoDigitacao.DeactivateInputField();
            campoDigitacao.interactable = false;
        }
        else
        {
            // Restaura o texto e devolve o foco ao campo
            campoDigitacao.interactable = true;

            campoDigitacao.SetTextWithoutNotify(textoPreservado);
            campoDigitacao.ActivateInputField();
        }
    }

    private void LimparBaloes()
    {
        foreach (BalaoEstudo balao in baloesAtivos)
        {
            if (balao != null)
            {
                balao.gameObject.SetActive(false);
                Destroy(balao.gameObject);
            }
        }

        baloesAtivos.Clear();
    }
}