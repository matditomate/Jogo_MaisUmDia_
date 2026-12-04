
using System;
using UnityEngine;
using UnityEngine.UI;

public class InterfaceCozinha : MonoBehaviour
{
    public event Action OnRefeicaoConcluida;
    public event Action OnRefeicaoCancelada;

    [Header("Mecanicas")]
    [SerializeField] private MecanicaCorteCozinha mecanicaCorte;
    [SerializeField] private MecanicaCozimentoCozinha mecanicaCozimento;

    [Header("Paineis")]
    [SerializeField] private CanvasGroup painelTabua;
    [SerializeField] private CanvasGroup painelFogao;

    [Header("Telas do Minigame")]
    [SerializeField] private GameObject painelTutorial;
    [SerializeField] private GameObject painelVitoria;
    [SerializeField] private GameObject painelDerrota;

    [Header("Botoes")]
    [SerializeField] private Button botaoTabua;
    [SerializeField] private Button botaoFogao;

    [Header("Aparencia")]
    [SerializeField, Range(0.1f, 1f)]
    private float opacidadeInativa = 0.45f;

    private bool configurado;
    private bool partidaEmAndamento;
    private bool modoFogao;
    private bool refeicaoPronta;

    public bool PartidaEmAndamento =>
        configurado && partidaEmAndamento;

    public bool PodeUsarFogao =>
        PartidaEmAndamento && modoFogao;

    private void OnEnable()
    {
        partidaEmAndamento = false;
        modoFogao = false;
        refeicaoPronta = false;

        configurado =
            mecanicaCorte != null &&
            mecanicaCozimento != null &&
            painelTabua != null &&
            painelFogao != null &&
            painelTutorial != null &&
            painelVitoria != null &&
            painelDerrota != null &&
            botaoTabua != null &&
            botaoFogao != null;

        if (mecanicaCorte != null)
            mecanicaCorte.PermitirCorte(false);

        if (!configurado)
        {
            Debug.LogError("[COZINHA] Interface nao configurada.");
            return;
        }

        MostrarTutorial();
    }

    private void MostrarTutorial()
    {
        EncerrarInteracoes();

        painelVitoria.SetActive(false);
        painelDerrota.SetActive(false);

        painelTutorial.transform.SetAsLastSibling();
        painelTutorial.SetActive(true);
    }

    public void Comecar()
    {
        if (!RotinaRobin.PodeIniciarMinigame())
        {
            return;
        }

        if (!configurado ||
            !painelTutorial.activeSelf ||
            partidaEmAndamento)
        {
            return;
        }

        if (!CooldownMinigames.PodeJogar(
            TipoMinigame.Cozinhar))
        {
            return;
        }

        IniciarPartida();
    }

    private void IniciarPartida()
    {
        painelTutorial.SetActive(false);
        painelVitoria.SetActive(false);
        painelDerrota.SetActive(false);

        partidaEmAndamento = true;

        MostrarTabua();
    }

    public void MostrarTabua()
    {
        if (!PartidaEmAndamento)
            return;

        modoFogao = false;

        mecanicaCorte.PermitirCorte(true);

        painelTabua.alpha = 1f;
        painelTabua.interactable = true;
        painelTabua.blocksRaycasts = true;

        painelFogao.alpha = opacidadeInativa;
        painelFogao.interactable = false;
        painelFogao.blocksRaycasts = false;

        botaoTabua.interactable = false;
        botaoFogao.interactable = true;
    }

    public void MostrarFogao()
    {
        if (!PartidaEmAndamento)
            return;

        modoFogao = true;

        mecanicaCorte.PermitirCorte(false);

        painelTabua.alpha = opacidadeInativa;
        painelTabua.interactable = false;
        painelTabua.blocksRaycasts = false;

        painelFogao.alpha = 1f;
        painelFogao.interactable = true;
        painelFogao.blocksRaycasts = true;

        botaoTabua.interactable = true;
        botaoFogao.interactable = false;
    }

    public void EncerrarInteracoes()
    {
        partidaEmAndamento = false;
        modoFogao = false;

        mecanicaCorte.PermitirCorte(false);

        painelTabua.interactable = false;
        painelTabua.blocksRaycasts = false;

        painelFogao.interactable = false;
        painelFogao.blocksRaycasts = false;

        botaoTabua.interactable = false;
        botaoFogao.interactable = false;
    }

    public void MostrarResultado(bool venceu)
    {
        if (!configurado)
            return;

        EncerrarInteracoes();

        painelTutorial.SetActive(false);

        refeicaoPronta = venceu;
        painelVitoria.SetActive(venceu);
        painelDerrota.SetActive(!venceu);

        if (venceu)
            painelVitoria.transform.SetAsLastSibling();
        else{
            painelDerrota.transform.SetAsLastSibling();
        }
    }

    public void TentarNovamente()
    {
        if (!RotinaRobin.PodeIniciarMinigame())
        {
            return;
        }

        if (!configurado ||
            !painelDerrota.activeSelf)
        {
            return;
        }

        if (!CooldownMinigames.PodeJogar(
            TipoMinigame.Cozinhar))
        {
            return;
        }

        EncerrarInteracoes();

        mecanicaCorte.enabled = false;
        mecanicaCozimento.enabled = false;

        mecanicaCorte.enabled = true;
        mecanicaCozimento.enabled = true;

        IniciarPartida();
    }

    public void Sair()
    {
        bool concluiuRefeicao = refeicaoPronta;
        refeicaoPronta = false;
        partidaEmAndamento = false;
        modoFogao = false;

        if (mecanicaCorte != null)
            mecanicaCorte.PermitirCorte(false);

        gameObject.SetActive(false);

        if (concluiuRefeicao)
            OnRefeicaoConcluida?.Invoke();
        else
            OnRefeicaoCancelada?.Invoke();
    }
}
