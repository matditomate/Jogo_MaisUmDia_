
using UnityEngine;
using UnityEngine.UI;

public class InterfaceCozinha : MonoBehaviour
{
    [Header("Mecanica")]
    [SerializeField] private MecanicaCorteCozinha mecanicaCorte;

    [Header("Paineis")]
    [SerializeField] private CanvasGroup painelTabua;
    [SerializeField] private CanvasGroup painelFogao;

    [Header("Botoes")]
    [SerializeField] private Button botaoTabua;
    [SerializeField] private Button botaoFogao;

    [Header("Aparencia")]
    [SerializeField, Range(0.1f, 1f)]
    private float opacidadeInativa = 0.45f;

    private bool partidaEncerrada;

    private void OnEnable()
    {
        partidaEncerrada = false;
        MostrarTabua();
    }

    public void MostrarTabua()
    {
        if (partidaEncerrada)
            return;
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
        partidaEncerrada = true;

        mecanicaCorte.PermitirCorte(false);

        painelTabua.interactable = false;
        painelTabua.blocksRaycasts = false;

        painelFogao.interactable = false;
        painelFogao.blocksRaycasts = false;

        botaoTabua.interactable = false;
        botaoFogao.interactable = false;
    }

    public void Sair()
    {
        mecanicaCorte.PermitirCorte(false);
        gameObject.SetActive(false);
    }
}
