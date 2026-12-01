
using System.Collections.Generic;
using UnityEngine;

public class DispersaoSpawner : MonoBehaviour
{
    [Header("Prefabs e UI")]
    [SerializeField] private GameObject prefabBola;
    [SerializeField] private RectTransform painelArea;

    [Header("Configurações do Minijogo")]
    [SerializeField] private float intervaloDuranteEstudo = 8f;
    [SerializeField] private float intervaloDuranteDispersao = 4f;
    [SerializeField] private int limiteBolasDerrota = 10;

    private LicaoDeCasaManager manager;

    private float cronometroSpawn;

    private List<Dispersao> bolasAtivas =
        new List<Dispersao>();

    public int TotalDeBolas => bolasAtivas.Count;

    public bool LimiteAtingido =>
        TotalDeBolas >= limiteBolasDerrota;

    public void Iniciar(LicaoDeCasaManager controlador)
    {
        manager = controlador;

        LimparBolas();

        cronometroSpawn = 0f;
    }

    public void Avancar(float delta)
    {
        if (manager == null || !manager.MinigameAtivo) return;

        cronometroSpawn += delta;

        // Define o intervalo de acordo com o estado atual
        float intervaloAtual = TotalDeBolas == 0
            ? intervaloDuranteEstudo
            : intervaloDuranteDispersao;

        if (cronometroSpawn >= intervaloAtual)
        {
            cronometroSpawn = 0f;

            GerarBolaAleatoria();
        }
    }

    private void GerarBolaAleatoria()
    {
        if (prefabBola == null || painelArea == null) return;

        GameObject novaBola = Instantiate(
            prefabBola,
            painelArea
        );

        Dispersao scriptBola = novaBola.GetComponent<Dispersao>();

        if (scriptBola == null)
        {
            Debug.LogError("O prefab precisa do script Dispersao!");
            Destroy(novaBola);
            return;
        }

        RectTransform rectBola =
            novaBola.GetComponent<RectTransform>();

        rectBola.anchorMin = new Vector2(0.5f, 0.5f);
        rectBola.anchorMax = new Vector2(0.5f, 0.5f);
        rectBola.pivot = new Vector2(0.5f, 0.5f);

        scriptBola.Iniciar(this);

        // Considera o tamanho inicial da bola
        float limiteX = Mathf.Max(
            0f,
            (painelArea.rect.width - rectBola.rect.width) / 2f
        );

        float limiteY = Mathf.Max(
            0f,
            (painelArea.rect.height - rectBola.rect.height) / 2f
        );

        float posX = Random.Range(-limiteX, limiteX);
        float posY = Random.Range(-limiteY, limiteY);

        rectBola.anchoredPosition = new Vector2(posX, posY);

        bolasAtivas.Add(scriptBola);
    }

    public void RemoverBola(Dispersao bola)
    {
        bolasAtivas.Remove(bola);

        // Dá ao jogador um novo intervalo de concentração
        // após eliminar todas as distrações
        if (TotalDeBolas == 0)
        {
            cronometroSpawn = 0f;
        }

        if (manager != null)
        {
            manager.AtualizarEstado();
        }
    }

    private void LimparBolas()
    {
        foreach (Dispersao bola in bolasAtivas)
        {
            if (bola != null)
            {
                bola.gameObject.SetActive(false);
                Destroy(bola.gameObject);
            }
        }

        bolasAtivas.Clear();
    }
}