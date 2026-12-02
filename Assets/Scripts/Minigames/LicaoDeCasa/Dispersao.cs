
using UnityEngine;
using UnityEngine.UI;

public class Dispersao : MonoBehaviour
{
    [Header("Sprites de Evolução")]
    [SerializeField] private Sprite sprite33Porcento;
    [SerializeField] private Sprite sprite66Porcento;
    [SerializeField] private Sprite sprite99Porcento;

    [Header("Configurações do Clicker")]
    [SerializeField] private float reducaoPorClique = 0.25f;
    [SerializeField] private float taxaCrescimento = 0.3f;
    [SerializeField] private float escalaMaxima = 3f;
    [SerializeField] private float tempoParaCrescer = 3f;
    [SerializeField] private float escalaMinima = 0.2f;
    [SerializeField] private float multiplicadorTamanho = 3f;

    private int cliquesTotais;
    private float tempoSemClique;

    private Image imagemComponente;
    private RectTransform rect;

    private DispersaoSpawner spawner;

    private bool destruida;
    private bool inicializada;

    public void Iniciar(DispersaoSpawner controlador)
    {
        spawner = controlador;

        rect = GetComponent<RectTransform>();
        imagemComponente = GetComponent<Image>();

        cliquesTotais = 0;
        tempoSemClique = 0f;
        destruida = false;

        rect.localScale = Vector3.one;

        AplicarSprite(sprite33Porcento);

        inicializada = true;
    }

    private void Update()
    {
        if (!inicializada || destruida) return;

        tempoSemClique += Time.unscaledDeltaTime;

        // Após alguns segundos sem clicar, a bola cresce
        if (tempoSemClique >= tempoParaCrescer)
        {
            float novaEscala = Mathf.Min(
                escalaMaxima,
                rect.localScale.x +
                taxaCrescimento * Time.unscaledDeltaTime
            );

            rect.localScale = new Vector3(
                novaEscala,
                novaEscala,
                1f
            );
        }
    }

    public void ClicouNaBola()
    {
        if (!inicializada || destruida) return;

        tempoSemClique = 0f;
        cliquesTotais++;

        // Reduz a escala sem permitir valores negativos
        float novaEscala = Mathf.Max(
            escalaMinima,
            rect.localScale.x - reducaoPorClique
        );

        rect.localScale = new Vector3(
            novaEscala,
            novaEscala,
            1f
        );

        AtualizarFase();
    }

    private void AtualizarFase()
    {
        if (cliquesTotais == 4)
        {
            AplicarSprite(sprite66Porcento);
        }
        else if (cliquesTotais == 7)
        {
            AplicarSprite(sprite99Porcento);
        }
        else if (cliquesTotais >= 10)
        {
            destruida = true;

            gameObject.SetActive(false);

            // Avisa o spawner de que a bola foi eliminada
            if (spawner != null)
            {
                spawner.RemoverBola(this);
            }

            Destroy(gameObject);
        }
    }

    private void AplicarSprite(Sprite novoSprite)
    {
        if (imagemComponente == null || novoSprite == null)
            return;

        imagemComponente.sprite = novoSprite;
        imagemComponente.SetNativeSize();

        rect.sizeDelta *= multiplicadorTamanho;
        rect.localScale = Vector3.one;
    }
}
