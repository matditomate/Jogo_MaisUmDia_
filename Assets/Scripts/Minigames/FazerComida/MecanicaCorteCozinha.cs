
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

    [Header("Transporte do Ingrediente")]
    [SerializeField] private Image itemSeguindoMouse;

    [SerializeField] private Vector2 deslocamentoItem =
        new Vector2(55f, -45f);

    [Header("Ingredientes da Receita")]
    [SerializeField] private Ingrediente[] ingredientes;

    [Header("Sons do Minigame")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip somCorte;

    private InterfaceCozinha interfaceCozinha;

    private int indiceAtual;
    private int cortesRealizados;

    private bool corteConcluido;
    private bool cortePermitido = true;
    private bool carregandoIngrediente;
    private bool usandoFaca;
    private bool cursorOriginalVisivel;
    private bool cursorPersonalizadoEstavaAtivo;
    private bool configurado;
    private bool estadoCursorRegistrado;
    private CursorLockMode bloqueioCursorOriginal;

    public int TotalIngredientes =>
        ingredientes == null ? 0 : ingredientes.Length;

    
    private void OnEnable()
    {
        interfaceCozinha = GetComponent<InterfaceCozinha>();

        // Guarda o estado original do cursor
        if (!estadoCursorRegistrado)
        {
            cursorOriginalVisivel = Cursor.visible;

            bloqueioCursorOriginal = Cursor.lockState;

            cursorPersonalizadoEstavaAtivo =
                cursorPersonalizadoDoJogo != null &&
                cursorPersonalizadoDoJogo.activeSelf;

            estadoCursorRegistrado = true;
        }

        carregandoIngrediente = false;
        usandoFaca = false;

        RestaurarCursor();
        EsconderItemTransportado();

        configurado = ValidarReferencias();

        if (!configurado)
            return;

        indiceAtual = 0;

        itemSeguindoMouse.raycastTarget = false;

        MostrarIngredienteAtual();
    }


    private bool ValidarReferencias()
    {
        if (areaTabua == null ||
            ingredienteAtual == null ||
            cursorFaca == null ||
            itemSeguindoMouse == null ||
            interfaceCozinha == null ||
            ingredientes == null ||
            ingredientes.Length == 0)
        {
            Debug.LogError(
                "[COZINHA] Referencias de corte incompletas.");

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
                Debug.LogError(
                    "[COZINHA] Ingrediente incompleto.");

                return false;
            }

            foreach (RectTransform ponto in ingrediente.pontosCorte)
            {
                if (ponto == null)
                {
                    Debug.LogError(
                        "[COZINHA] Ponto de corte nao configurado.");

                    return false;
                }
            }
        }

        return true;
    }

    public void PermitirCorte(bool permitir)
    {
        cortePermitido = permitir;

        if (!permitir)
            RestaurarCursor();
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
        carregandoIngrediente = false;

        EsconderItemTransportado();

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
        if (!configurado ||
            !interfaceCozinha.PartidaEmAndamento)
        {
            RestaurarCursor();
            EsconderItemTransportado();

            return;
        }

        Vector2 mouse = PosicaoMouse();

        if (carregandoIngrediente)
        {
            RestaurarCursor();

            AtualizarItemTransportado(mouse);

            return;
        }

        if (!cortePermitido ||
            indiceAtual >= ingredientes.Length ||
            !areaTabua.gameObject.activeInHierarchy)
        {
            RestaurarCursor();

            return;
        }

        if (corteConcluido)
        {
            RestaurarCursor();

            if (Clicou() &&
                RectTransformUtility.RectangleContainsScreenPoint(
                    ingredienteAtual.rectTransform,
                    mouse,
                    null))
            {
                ColetarIngrediente(mouse);
            }

            return;
        }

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

                if (audioSource != null && somCorte != null)
                {
                    audioSource.PlayOneShot(somCorte);
                }

                if (cortesRealizados >= atual.pontosCorte.Length)
                {
                    ingredienteAtual.sprite = atual.cortado;

                    corteConcluido = true;

                    RestaurarCursor();

                    Debug.Log("[COZINHA] " +
                        atual.nome + " cortado!");
                }

                break;
            }
        }
    }

    private void ColetarIngrediente(Vector2 mouse)
    {
        if (!corteConcluido ||
            carregandoIngrediente ||
            indiceAtual >= ingredientes.Length)
        {
            return;
        }

        carregandoIngrediente = true;

        itemSeguindoMouse.sprite =
            ingredientes[indiceAtual].cortado;

        ingredienteAtual.gameObject.SetActive(false);

        RestaurarCursor();

        AtualizarItemTransportado(mouse);

        Debug.Log("[COZINHA] Ingrediente coletado: " +
            ingredientes[indiceAtual].nome);
    }

    private void AtualizarItemTransportado(Vector2 mouse)
    {
        RectTransform pai =
            itemSeguindoMouse.rectTransform.parent as RectTransform;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            pai, mouse, null, out Vector2 posicao))
        {
            Vector2 destino = posicao + deslocamentoItem;

            itemSeguindoMouse.rectTransform.localPosition =
                new Vector3(destino.x, destino.y, 0f);
        }

        itemSeguindoMouse.gameObject.SetActive(true);
    }

    private void EsconderItemTransportado()
    {
        if (itemSeguindoMouse != null)
        {
            itemSeguindoMouse.gameObject.SetActive(false);
        }
    }

    public bool TentarEnviarIngrediente(out Ingrediente enviado)
    {
        enviado = null;

        if (!isActiveAndEnabled ||
            !configurado ||
            !interfaceCozinha.PodeUsarFogao ||
            !corteConcluido ||
            !carregandoIngrediente ||
            indiceAtual >= ingredientes.Length)
        {
            return false;
        }

        enviado = ingredientes[indiceAtual];

        carregandoIngrediente = false;

        EsconderItemTransportado();

        indiceAtual++;

        RestaurarCursor();

        MostrarIngredienteAtual();

        return true;
    }

    
    private void MostrarFaca(Vector2 mouse)
    {
        if (cursorFaca == null ||
            cursorFaca.sprite == null ||
            !cursorFaca.enabled ||
            cursorFaca.color.a <= 0f)
        {
            RestaurarCursor();
            return;
        }

        RectTransform pai =
            cursorFaca.rectTransform.parent as RectTransform;

        if (pai == null || !pai.gameObject.activeInHierarchy)
        {
            RestaurarCursor();
            return;
        }

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            pai, mouse, null, out Vector2 posicao))
        {
            RestaurarCursor();
            return;
        }

        // Atualiza a posicao da faca
        cursorFaca.rectTransform.localPosition =
            new Vector3(posicao.x, posicao.y, 0f);

        // Impede que a faca bloqueie os cliques
        cursorFaca.raycastTarget = false;

        // Ativa a faca
        cursorFaca.gameObject.SetActive(true);

        if (!cursorFaca.isActiveAndEnabled)
        {
            RestaurarCursor();
            return;
        }

        usandoFaca = true;

        if (cursorPersonalizadoDoJogo != null &&
            cursorPersonalizadoDoJogo.activeSelf)
        {
            cursorPersonalizadoDoJogo.SetActive(false);
        }

        // Esconde o cursor normal somente depois
        // de ativar a faca
        Cursor.visible = false;
    }


    
    
    private void RestaurarCursor()
    {
        if (cursorFaca != null)
            cursorFaca.gameObject.SetActive(false);

        usandoFaca = false;

        if (!estadoCursorRegistrado || !isActiveAndEnabled)
            return;

        // Desativa o cursor personalizado do cenario
        if (cursorPersonalizadoDoJogo != null &&
            cursorPersonalizadoDoJogo.activeSelf)
        {
            cursorPersonalizadoDoJogo.SetActive(false);
        }

        // Garante a visibilidade do cursor padrao
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }



    
    private void OnDisable()
    {
        carregandoIngrediente = false;
        usandoFaca = false;

        if (cursorFaca != null)
            cursorFaca.gameObject.SetActive(false);

        EsconderItemTransportado();

        // Restaura o estado anterior ao minigame
        if (estadoCursorRegistrado)
        {
            if (cursorPersonalizadoDoJogo != null)
            {
                cursorPersonalizadoDoJogo.SetActive(
                    cursorPersonalizadoEstavaAtivo
                );
            }

            Cursor.lockState = bloqueioCursorOriginal;
            Cursor.visible = cursorOriginalVisivel;

            estadoCursorRegistrado = false;
        }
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
