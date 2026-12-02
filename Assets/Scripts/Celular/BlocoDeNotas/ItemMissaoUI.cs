using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemMissaoUI : MonoBehaviour
{
    [Header("Referências da UI")]
    [SerializeField] private TMP_Text txtNomeMissao;
    [SerializeField] private Button btnConcluirTexto; // Botão na linha/texto
    [SerializeField] private Button btnNotificar;
    [SerializeField] private GameObject imgConcluida;

    [Header("Visual do Botão / Sino")]
    [SerializeField] private Image imgBotaoNotificar;
    [SerializeField] private Sprite spriteSinoAtivo;
    [SerializeField] private Sprite spriteSinoInativo;
    [SerializeField] private Color corAtivo = new Color(1f, 0.82f, 0.2f, 1f);
    [SerializeField] private Color corInativo = new Color(0.65f, 0.65f, 0.65f, 0.75f);

    [Header("Visual de Concluída")]
    [SerializeField] private CanvasGroup canvasGroupLinha;
    [SerializeField][Range(0.2f, 1f)] private float alphaConcluida = 0.55f;
    [SerializeField] private GameObject linhaRisco;

    public event Action<string> OnAlternarNotificacaoSolicitado;
    public event Action<string> OnAlternarConclusaoSolicitado;

    private string idMissaoAtual;
    private bool notificarAtual;
    private bool concluidaAtual;

    private void Awake()
    {
        if (txtNomeMissao == null)
            txtNomeMissao = GetComponentInChildren<TMP_Text>(true);

        if (btnConcluirTexto == null && txtNomeMissao != null)
            btnConcluirTexto = txtNomeMissao.GetComponent<Button>();

        if (btnConcluirTexto == null)
            btnConcluirTexto = GetComponent<Button>();

        if (btnNotificar == null)
        {
            Transform notifTransform = transform.Find("BtnNotificar");
            if (notifTransform != null)
                btnNotificar = notifTransform.GetComponent<Button>();
        }

        if (imgBotaoNotificar == null && btnNotificar != null)
            imgBotaoNotificar = btnNotificar.GetComponent<Image>();

        if (imgConcluida == null)
        {
            Transform concluidaTransform = transform.Find("ImgConcluida");
            if (concluidaTransform != null)
                imgConcluida = concluidaTransform.gameObject;
        }

        if (linhaRisco == null && txtNomeMissao != null)
        {
            Transform riscoTransform = txtNomeMissao.transform.Find("Risco");
            if (riscoTransform != null)
                linhaRisco = riscoTransform.gameObject;
        }

        if (canvasGroupLinha == null)
            canvasGroupLinha = GetComponent<CanvasGroup>();

        if (btnConcluirTexto != null && btnConcluirTexto != btnNotificar)
        {
            btnConcluirTexto.onClick.RemoveAllListeners();
            btnConcluirTexto.onClick.AddListener(AoClicarConcluir);
            Debug.Log($"[DEBUG] Listener adicionado em {btnConcluirTexto.gameObject.name}!");
        }

        if (btnNotificar != null)
        {
            btnNotificar.onClick.RemoveAllListeners();
            btnNotificar.onClick.AddListener(AoClicarNotificar);
        }
    }

    private void OnDestroy()
    {
        if (btnConcluirTexto != null && btnConcluirTexto != btnNotificar)
            btnConcluirTexto.onClick.RemoveListener(AoClicarConcluir);

        if (btnNotificar != null)
            btnNotificar.onClick.RemoveListener(AoClicarNotificar);
    }

    public void Configurar(MissaoBlocoNotasData dados)
    {
        idMissaoAtual = dados.id;
        notificarAtual = dados.notificarHoje;
        concluidaAtual = dados.concluidaHoje;

        if (txtNomeMissao != null)
            txtNomeMissao.text = dados.nomeExibicao;

        AplicarVisualEstado();
    }

    public void AtualizarEstado(bool notificarHoje, bool concluidaHoje)
    {
        notificarAtual = notificarHoje;
        concluidaAtual = concluidaHoje;
        AplicarVisualEstado();
    }

    private void AplicarVisualEstado()
    {
        if (txtNomeMissao != null)
        {
            if (concluidaAtual)
                txtNomeMissao.fontStyle |= FontStyles.Strikethrough;
            else
                txtNomeMissao.fontStyle &= ~FontStyles.Strikethrough;

            txtNomeMissao.ForceMeshUpdate();
        }

        if (linhaRisco != null)
            linhaRisco.SetActive(concluidaAtual);

        if (imgConcluida != null)
            imgConcluida.SetActive(concluidaAtual);

        if (btnNotificar != null)
            btnNotificar.interactable = !concluidaAtual;

        if (imgBotaoNotificar != null)
        {
            bool ativo = notificarAtual && !concluidaAtual;
            if (spriteSinoAtivo != null && spriteSinoInativo != null)
                imgBotaoNotificar.sprite = ativo ? spriteSinoAtivo : spriteSinoInativo;

            imgBotaoNotificar.color = ativo ? corAtivo : corInativo;
        }

        if (canvasGroupLinha != null)
            canvasGroupLinha.alpha = concluidaAtual ? alphaConcluida : 1f;
    }

    private void AoClicarNotificar()
    {
        if (string.IsNullOrEmpty(idMissaoAtual))
            return;

        if (BlocoDeNotasManager.Instance != null)
        {
            BlocoDeNotasManager.Instance.AlternarNotificacaoMissao(idMissaoAtual);
            notificarAtual = !notificarAtual;
            AplicarVisualEstado();
        }

        OnAlternarNotificacaoSolicitado?.Invoke(idMissaoAtual);
    }

    private void AoClicarConcluir()
    {
        if (string.IsNullOrEmpty(idMissaoAtual))
            return;

        if (UnityEngine.EventSystems.EventSystem.current != null)
            UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);

        if (BlocoDeNotasManager.Instance != null)
        {
            BlocoDeNotasManager.Instance.AlternarConclusaoMissao(idMissaoAtual);

            concluidaAtual = !concluidaAtual;
            if (concluidaAtual)
                notificarAtual = false;

            AplicarVisualEstado();
        }

        OnAlternarConclusaoSolicitado?.Invoke(idMissaoAtual);
    }
}