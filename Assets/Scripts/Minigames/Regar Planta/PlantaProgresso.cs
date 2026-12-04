using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections; // IMPORTANTE: Necessário para usar Corotinas (IEnumerator)

public class PlantaProgresso : MonoBehaviour
{
    [SerializeField] private float aguaAtual = 0f;
    [SerializeField] private float aguaMaxima = 100f;
    [SerializeField] private float velocidadRegar = 25f;

    [Header("Cooldown")]
    [SerializeField, Min(1)]
    private int minutosCooldown = 360;

    private bool plantaSatisfeita = false;

    private static int plantasResolvidas = 0;
    [SerializeField] private GameObject painelMinigame;
    [SerializeField] private GameObject fundoSala;
    [SerializeField] private GameObject fundoSacada;
    [SerializeField] private GameObject vassouraObject;

    [Header("Evolução da Planta")]
    [SerializeField] private Sprite sprite25Porcento;
    [SerializeField] private Sprite sprite50Porcento;
    [SerializeField] private Sprite sprite75Porcento;

    private Image imagemComponente;
    private Sprite spriteInicial;
    private GameManager scriptCasa;

    public AudioClip somRegando;

    private void Awake()
    {
        imagemComponente = GetComponent<Image>();
        if (imagemComponente != null)
        {
            spriteInicial = imagemComponente.sprite;
        }

        scriptCasa = Object.FindAnyObjectByType<GameManager>();
    }

    private void OnEnable()
    {
        aguaAtual = 0f;
        plantaSatisfeita = false;
        plantasResolvidas = 0;

        if (imagemComponente != null && spriteInicial != null)
        {
            imagemComponente.sprite = spriteInicial;
        }
    }

    void Update()
    {
        if (plantaSatisfeita) return;

        if (Input.GetMouseButton(0))
        {
            if (EventSystem.current.IsPointerOverGameObject() &&
                RectTransformUtility.RectangleContainsScreenPoint(GetComponent<RectTransform>(), Input.mousePosition))
            {
                RegarPlanta();

                if (somRegando != null)
                {
                    GameManager.instance.som.TocarLooping(somRegando);
                }
                return;
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            GameManager.instance.som.PararLooping();
        }
    }

    void RegarPlanta()
    {
        if (plantaSatisfeita) return;

        aguaAtual += velocidadRegar * Time.deltaTime;
        aguaAtual = Mathf.Clamp(aguaAtual, 0f, aguaMaxima);

        Debug.Log($"{gameObject.name} recebendo água: {aguaAtual}");
        AtualizarSpriteProgresso();

        if (aguaAtual >= aguaMaxima)
        {
            plantaSatisfeita = true;
            plantasResolvidas++;
            Debug.Log($"{gameObject.name} totalmente regada! Total resolvidas: {plantasResolvidas}");

            // Força o som a parar imediatamente no momento do acerto
            GameManager.instance.som.PararLooping();

            ChecarFinalJogo();
        }
    }

    void AtualizarSpriteProgresso()
    {
        if (imagemComponente == null) return;

        float porcentagem = ((float)aguaAtual / aguaMaxima) * 100f;

        if (porcentagem >= 75f && sprite75Porcento != null)
        {
            AplicarSprite(sprite75Porcento);
        }
        else if (porcentagem >= 50f && sprite50Porcento != null)
        {
            AplicarSprite(sprite50Porcento);
        }
        else if (porcentagem >= 25f && sprite25Porcento != null)
        {
            AplicarSprite(sprite25Porcento);
        }
    }

    void AplicarSprite(Sprite novoSprite)
    {
        imagemComponente.sprite = novoSprite;

        imagemComponente.SetNativeSize();

        RectTransform rect = imagemComponente.GetComponent<RectTransform>();

        rect.sizeDelta *= 3f;
    }

    void ChecarFinalJogo()
    {
        if (plantasResolvidas == 2)
        {
            Debug.Log("Minigame Plantas Concluído com Sucesso!");
            if (vassouraObject != null)
            {
                vassouraObject.SetActive(true); 
            }

            StartCoroutine(FecharPainelComSeguranca());
        }
    }

    private IEnumerator FecharPainelComSeguranca()
    {
        if (GameManager.instance.som != null)
        {
            GameManager.instance.som.PararLooping();
        }

        yield return new WaitForEndOfFrame();

        CooldownMinigames.TentarRegistrarVitoria(
            TipoMinigame.RegarPlantas,
            minutosCooldown
        );

        GameManager.instance.statusRobin.AlterarDiversao(4);
        GameManager.instance.statusRobin.AlterarProgresso(2);
        GameManager.instance.statusCasa.AlterarAguaPlanta(4);
        GameManager.instance.tempo.AvancarHoras(0.75f);

        Cursor.visible = true;

        if (fundoSacada != null)
            fundoSacada.SetActive(true);

        if (fundoSala != null)
            fundoSala.SetActive(true);

        if (painelMinigame != null)
            painelMinigame.SetActive(false);

        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.StartDialogue("apos_regar_plantas");
        }
        else
        {
            Debug.LogWarning("DialogueManager nao encontrado.");
        }
    }


    private void OnDisable()
    {
        if (GameManager.instance.som != null)
        {
            GameManager.instance.som.PararLooping();
        }
    }
}
