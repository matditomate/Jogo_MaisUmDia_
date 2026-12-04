using UnityEngine;

public class HudManager : MonoBehaviour
{
    public static HudManager instance;
    [SerializeField] private GameObject efeitoAnsiedade;
    [SerializeField] private AnsiedadeAnim animacaoAnsiedade;

    public bool ProntoParaAnsiedade =>
        efeitoAnsiedade != null && animacaoAnsiedade != null && animacaoAnsiedade.minigame != null;

    void Awake()
    {
        if (instance != null)
        {
            if (instance.ProntoParaAnsiedade || !ProntoParaAnsiedade)
            {
                Destroy(gameObject);
                return;
            }

            instance.gameObject.SetActive(false);
            Destroy(instance.gameObject);
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        AtualizarAnsiedade();
    }

    public void AtualizarAnsiedade()
    {
        if (!ProntoParaAnsiedade || DataManager.instance == null)
            return;

        bool exibirEfeito = DataManager.instance.ansiedadeRobin >= GameManager.LIMIAR_EFEITO_ANSIEDADE;
        if (!exibirEfeito && !efeitoAnsiedade.activeSelf)
            return;

        if (exibirEfeito)
            efeitoAnsiedade.SetActive(true);

        animacaoAnsiedade.AtualizarEstadoAnsiedade();

        if (!exibirEfeito)
            efeitoAnsiedade.SetActive(false);
    }
}
