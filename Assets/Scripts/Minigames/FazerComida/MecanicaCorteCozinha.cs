
using UnityEngine;
using UnityEngine.UI;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class MecanicaCorteCozinha : MonoBehaviour
{

    [System.Serializable]
    public class Ingrediente
    {
        public string nome;
        public Sprite inteiro;
        public Sprite cortado;
        public RectTransform[] pontosCorte;
        public Sprite cru;
        public Sprite cozinhando;
        public Sprite noPonto;
        public Sprite queimado;

        [Header("Tempos de Cozimento")]
        [Min(0.1f)] public float duracaoCru = 2f;
        [Min(0.1f)] public float duracaoCozinhando = 6f;
        [Min(0.1f)] public float duracaoNoPonto = 4f;

        public float TempoPronto =>
            duracaoCru + duracaoCozinhando;

        public float TempoQueimar =>
            TempoPronto + duracaoNoPonto;
    }

    [Header("Referencias")]
    [SerializeField] private RectTransform areaTabua;
    [SerializeField] private Image ingredienteAtual;
    [SerializeField] private Image cursorFaca;
    [SerializeField] private GameObject cursorPersonalizadoDoJogo;

    [Header("Ingredientes da Receita")]
    [SerializeField] private Ingrediente[] ingredientes;

    private int indiceAtual;
    private int cortesRealizados;
    private bool corteConcluido;
    private bool usandoFaca;
    private bool cursorOriginalVisivel;
    private bool cursorPersonalizadoEstavaAtivo;
    private bool configurado;

    public int TotalIngredientes =>
    ingredientes == null ? 0 : ingredientes.Length;

    private bool cortePermitido = true;

    public void PermitirCorte(bool permitir)
    {
        cortePermitido = permitir;

        if (!permitir)
            RestaurarCursor();
    }

    private void OnEnable()
    {
        configurado = ValidarReferencias();

        if (!configurado)
            return;

        indiceAtual = 0;

        RestaurarCursor();
        MostrarIngredienteAtual();
    }

    private bool ValidarReferencias()
    {
        if (areaTabua == null ||
            ingredienteAtual == null ||
            cursorFaca == null ||
            ingredientes == null ||
            ingredientes.Length == 0)
        {
            Debug.LogError("[COZINHA] Referencias de corte incompletas.");
            return false;
        }

        foreach (Ingrediente ingrediente in ingredientes)
        {
            if (ingrediente == null ||
                ingrediente.inteiro == null ||
                ingrediente.cortado == null ||
                ingrediente.cru == null ||
                ingrediente.cozinhando == null ||
                ingrediente.noPonto == null ||
                ingrediente.queimado == null ||
                ingrediente.pontosCorte == null ||
                ingrediente.pontosCorte.Length == 0)
            {
                Debug.LogError("[COZINHA] Ingrediente incompleto.");
                return false;
            }

            foreach (RectTransform ponto in ingrediente.pontosCorte)
            {
                if (ponto == null)
                {
                    Debug.LogError("[COZINHA] Ponto de corte nao configurado.");
                    return false;
                }
            }
        }

        return true;
    }

    private void MostrarIngredienteAtual()
    {
        foreach (Ingrediente ingrediente in ingredientes)
        {
            foreach (RectTransform ponto in ingrediente.pontosCorte)
            {
                ponto.gameObject.SetActive(false);
            }
        }

        cortesRealizados = 0;
        corteConcluido = false;

        if (indiceAtual >= ingredientes.Length)
        {
            ingredienteAtual.gameObject.SetActive(false);
            RestaurarCursor();
            return;
        }

        Ingrediente atual = ingredientes[indiceAtual];

        ingredienteAtual.sprite = atual.inteiro;
        ingredienteAtual.gameObject.SetActive(true);

        foreach (RectTransform ponto in atual.pontosCorte)
        {
            ponto.gameObject.SetActive(true);
        }
    }

    private void Update()
    {
        if (!cortePermitido)
        {
            RestaurarCursor();
            return;
        }

        if (!configurado ||
            indiceAtual >= ingredientes.Length ||
            corteConcluido ||
            !areaTabua.gameObject.activeInHierarchy)
        {
            RestaurarCursor();
            return;
        }

        Vector2 mouse = PosicaoMouse();

        if (!RectTransformUtility.RectangleContainsScreenPoint(
            areaTabua, mouse, null))
        {
            RestaurarCursor();
            return;
        }

        MostrarFaca(mouse);

        if (!Clicou())
            return;

        Ingrediente atual = ingredientes[indiceAtual];

        foreach (RectTransform ponto in atual.pontosCorte)
        {
            if (!ponto.gameObject.activeInHierarchy)
                continue;

            if (RectTransformUtility.RectangleContainsScreenPoint(
                ponto, mouse, null))
            {
                ponto.gameObject.SetActive(false);
                cortesRealizados++;

                if (cortesRealizados >= atual.pontosCorte.Length)
                {
                    ingredienteAtual.sprite = atual.cortado;
                    corteConcluido = true;

                    RestaurarCursor();

                    Debug.Log("[COZINHA] " + atual.nome + " cortado!");
                }

                break;
            }
        }
    }

    public bool TentarEnviarIngrediente(out Ingrediente enviado)
    {
        enviado = null;

        if (!isActiveAndEnabled ||
            !configurado ||
            !corteConcluido ||
            indiceAtual >= ingredientes.Length)
        {
            return false;
        }

        enviado = ingredientes[indiceAtual];

        indiceAtual++;

        RestaurarCursor();
        MostrarIngredienteAtual();

        return true;
    }

    private void MostrarFaca(Vector2 mouse)
    {
        if (!usandoFaca)
        {
            cursorOriginalVisivel = Cursor.visible;

            cursorPersonalizadoEstavaAtivo =
                cursorPersonalizadoDoJogo != null &&
                cursorPersonalizadoDoJogo.activeSelf;

            usandoFaca = true;

            if (cursorPersonalizadoDoJogo != null)
                cursorPersonalizadoDoJogo.SetActive(false);
        }

        Cursor.visible = false;

        RectTransform pai =
            cursorFaca.rectTransform.parent as RectTransform;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            pai, mouse, null, out Vector2 posicao))
        {
            cursorFaca.rectTransform.localPosition =
                new Vector3(posicao.x, posicao.y, 0f);
        }

        cursorFaca.gameObject.SetActive(true);
    }

    private void RestaurarCursor()
    {
        if (cursorFaca != null)
            cursorFaca.gameObject.SetActive(false);

        if (!usandoFaca)
            return;

        usandoFaca = false;

        if (cursorPersonalizadoDoJogo != null)
        {
            cursorPersonalizadoDoJogo.SetActive(
                cursorPersonalizadoEstavaAtivo);
        }

        Cursor.visible = cursorOriginalVisivel;
    }

    private void OnDisable()
    {
        RestaurarCursor();
    }

    private Vector2 PosicaoMouse()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null
            ? Mouse.current.position.ReadValue()
            : Vector2.zero;
#else
        return Input.mousePosition;
#endif
    }

    private bool Clicou()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null &&
               Mouse.current.leftButton.wasPressedThisFrame;
#else
        return Input.GetMouseButtonDown(0);
#endif
    }
}
