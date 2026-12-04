using System.Collections.Generic;
using UnityEngine;

public class RitmoSpawner : MonoBehaviour
{
    private const int ReducaoAnsiedadeAoVencer = 4;
    private static RitmoSpawner instanciaAtiva;

    [Header("Prefabs e UI")]
    [SerializeField] private GameObject prefabBolaRitmo; 
    [SerializeField] private RectTransform painelArea;     

    [Header("Configurações do Ritmo")]
    [SerializeField] private float tempoEntreBolas = 1.0f; 

    [Header("Regras de Fim de Jogo")]
    [SerializeField] private int pontosParaVencer = 30; // Jogo acaba quando atingir isso

    private bool jogoAtivo = false;
    private float cronometro = 0f;
    private int pontuacaoAtual = 0;
    private float ansiedadeInicial;
    private readonly List<GameObject> bolasDaSessao = new List<GameObject>();

    public static bool TentarObterAnsiedadeVisual(out float ansiedade)
    {
        if (instanciaAtiva == null || !instanciaAtiva.jogoAtivo)
        {
            ansiedade = 0f;
            return false;
        }

        // A barra acompanha os acertos; a redução real é aplicada na vitória.
        float progresso = Mathf.Clamp01((float)instanciaAtiva.pontuacaoAtual /
            Mathf.Max(1, instanciaAtiva.pontosParaVencer));
        float ansiedadeFinal = Mathf.Max(0f, instanciaAtiva.ansiedadeInicial - ReducaoAnsiedadeAoVencer);
        ansiedade = Mathf.Lerp(instanciaAtiva.ansiedadeInicial, ansiedadeFinal, progresso);
        return true;
    }

    private void OnEnable()
    {
        jogoAtivo = true;
        cronometro = 0f;
        pontuacaoAtual = 0;
        ansiedadeInicial = DataManager.instance != null
            ? DataManager.instance.ansiedadeRobin : GameManager.LIMIAR_CRISE_ANSIEDADE;
        instanciaAtiva = this;
    }

    private void OnDisable()
    {
        jogoAtivo = false;
        if (instanciaAtiva == this)
            instanciaAtiva = null;

        // As bolas pertencem ao painel do efeito, fora do objeto do spawner.
        foreach (GameObject bola in bolasDaSessao)
        {
            if (bola == null)
                continue;

            RitmoSkillCheck ritmo = bola.GetComponent<RitmoSkillCheck>();
            if (ritmo != null)
                ritmo.aoComputarPontos.RemoveListener(AdicionarPontos);

            bola.SetActive(false);
            Destroy(bola);
        }
        bolasDaSessao.Clear();
    }

    void Update()
    {
        if (!jogoAtivo) return;

        cronometro += Time.deltaTime;

        if (cronometro >= tempoEntreBolas)
        {
            cronometro = 0f; 
            SpawnarNovaBola();
        }
    }

    void SpawnarNovaBola()
    {
        if (prefabBolaRitmo == null || painelArea == null) return;

        GameObject novaBola = Instantiate(prefabBolaRitmo, painelArea);
        bolasDaSessao.RemoveAll(bola => bola == null);
        bolasDaSessao.Add(novaBola);
        RectTransform rectBola = novaBola.GetComponent<RectTransform>();

        rectBola.localScale = Vector3.one;
        rectBola.anchorMin = new Vector2(0.5f, 0.5f);
        rectBola.anchorMax = new Vector2(0.5f, 0.5f);
        rectBola.pivot = new Vector2(0.5f, 0.5f);

        float margem = 60f;
        float limiteX = Mathf.Max(0, (painelArea.rect.width / 2f) - margem);
        float limiteY = Mathf.Max(0, (painelArea.rect.height / 2f) - margem);

        float posX = Random.Range(-limiteX, limiteX);
        float posY = Random.Range(-limiteY, limiteY);

        rectBola.anchoredPosition = new Vector2(posX, posY);

        // Cada acerto atualiza a pontuação usada pela barra de ansiedade.
        RitmoSkillCheck scriptBola = novaBola.GetComponent<RitmoSkillCheck>();
        if (scriptBola != null)
        {
            scriptBola.aoComputarPontos.AddListener(AdicionarPontos);
        }
    }

    // Essa função será chamada automaticamente pela bolinha
    public void AdicionarPontos(int quantidade)
    {
        if (!jogoAtivo) return;

        pontuacaoAtual += quantidade;
        // Se quiser impedir que os pontos fiquem negativos:
        pontuacaoAtual = Mathf.Max(0, pontuacaoAtual); 

        Debug.Log($"Pontuação Atual: {pontuacaoAtual} / {pontosParaVencer}");

        // Checa a condição de vitória
        if (pontuacaoAtual >= pontosParaVencer)
        {
            FinalizarJogo();
        }
    }

    void FinalizarJogo()
    {
        jogoAtivo = false;
        Debug.Log("PARABÉNS! Você atingiu a pontuação e venceu o jogo de ritmo!");
        GameManager.instance.statusRobin.AlterarAnsiedade(-ReducaoAnsiedadeAoVencer);
        GameManager.instance.statusRobin.AlterarEnergia(1);
    }

}
