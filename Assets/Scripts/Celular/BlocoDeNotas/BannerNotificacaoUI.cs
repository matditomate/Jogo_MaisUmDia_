using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BannerNotificacaoUI : MonoBehaviour
{
    [Header("Componentes do Banner")]
    [Tooltip("Filho com o visual do banner. É ele que liga e desliga.")]
    [SerializeField] private GameObject painelBanner;
    [SerializeField] private TMP_Text txtNotificacao;
    [SerializeField] private Button btnAbrirApp;
    [SerializeField] private float duracaoVisivel = 5f;

    [Header("Áudio Opcional")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip somNotificacao;

    [Header("Navegação ao Abrir o App")]
    [SerializeField] private GameObject objetoCelular;
    [SerializeField] private GameObject painelDesbloqueado;
    [SerializeField] private GameObject painelBloqueio;
    [SerializeField] private GameObject blocoDeNotasInterface;
    [SerializeField] private GameObject outrosAppsParaFechar;

    private float contadorTempo;
    private bool estaVisivel;

    private void Awake()
    {
        if (btnAbrirApp != null)
            btnAbrirApp.onClick.AddListener(AbrirBlocoDeNotas);

        EsconderBannerImediatamente();
    }

    private void Start()
    {
        if (BlocoDeNotasManager.Instance != null)
            BlocoDeNotasManager.Instance.OnNovaNotificacaoPronta += ReceberNotificacao;
    }

    private void OnDestroy()
    {
        if (BlocoDeNotasManager.Instance != null)
            BlocoDeNotasManager.Instance.OnNovaNotificacaoPronta -= ReceberNotificacao;

        if (btnAbrirApp != null)
            btnAbrirApp.onClick.RemoveListener(AbrirBlocoDeNotas);
    }

    private void Update()
    {
        if (!estaVisivel)
        {
            var manager = BlocoDeNotasManager.Instance;
            if (manager != null &&
                !manager.bloquearNotificacoesTemporariamente &&
                manager.TemNotificacaoNaFila())
            {
                MostrarBanner(manager.ConsumirProximaNotificacao());
            }
            return;
        }

        contadorTempo -= Time.deltaTime;
        if (contadorTempo <= 0f)
            EsconderBannerImediatamente();
    }

    private void ReceberNotificacao(string mensagem)
    {
        var manager = BlocoDeNotasManager.Instance;
        if (!estaVisivel && manager != null && !manager.bloquearNotificacoesTemporariamente)
        {
            string msg = manager.ConsumirProximaNotificacao();
            if (!string.IsNullOrEmpty(msg))
                MostrarBanner(msg);
        }
    }

    private void MostrarBanner(string mensagem)
    {
        if (txtNotificacao != null)
            txtNotificacao.text = mensagem;

        contadorTempo = duracaoVisivel;
        estaVisivel = true;

        if (painelBanner != null)
            painelBanner.SetActive(true);

        if (audioSource != null && somNotificacao != null)
            audioSource.PlayOneShot(somNotificacao);
    }

    public void EsconderBannerImediatamente()
    {
        estaVisivel = false;
        contadorTempo = 0f;

        if (painelBanner != null)
            painelBanner.SetActive(false);
    }

    public void AbrirBlocoDeNotas()
    {
        if (BloqueioInteracoesMinigame.AnsiedadeEmAndamento)
            return;

        EsconderBannerImediatamente();

        if (objetoCelular != null) objetoCelular.SetActive(true);
        if (painelBloqueio != null) painelBloqueio.SetActive(false);
        if (painelDesbloqueado != null) painelDesbloqueado.SetActive(true);
        if (outrosAppsParaFechar != null) outrosAppsParaFechar.SetActive(false);
        if (blocoDeNotasInterface != null) blocoDeNotasInterface.SetActive(true);
    }
}
