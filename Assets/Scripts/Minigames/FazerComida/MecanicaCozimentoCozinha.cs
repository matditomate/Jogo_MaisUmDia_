
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MecanicaCozimentoCozinha : MonoBehaviour
{
    [System.Serializable]
    private class BocaFogao
    {
        public Image frigideira;
        public Image preenchimento;

        [System.NonSerialized] public float tempo;
        [System.NonSerialized] public bool cozinhando;
        [System.NonSerialized] public bool queimado;

        [System.NonSerialized]
        public MecanicaCorteCozinha.Ingrediente ingrediente;
    }

    [Header("Bocas do Fogao")]
    [SerializeField] private BocaFogao boca1;
    [SerializeField] private BocaFogao boca2;

    [Header("Integracao com a Tabua")]
    [SerializeField] private MecanicaCorteCozinha mecanicaCorte;

    [Header("Sprite")]
    [SerializeField] private Sprite frigideiraVazia;

    [Header("Progresso da Receita")]
    [SerializeField] private TMP_Text textoProgresso;
    [SerializeField] private InterfaceCozinha interfaceCozinha;

    [Header("Cooldown")]

    [SerializeField, Min(1)]
    private int minutosCooldown = 180;

    private bool configurado;
    private int ingredientesProntos;
    private bool partidaEncerrada;

    private void OnEnable()
    {
        ingredientesProntos = 0;
        partidaEncerrada = false;

        configurado =
            BocaValida(boca1) &&
            BocaValida(boca2) &&
            mecanicaCorte != null &&
            frigideiraVazia != null &&
            textoProgresso != null &&
            interfaceCozinha != null;

        if (!configurado)
        {
            Debug.LogError("[COZINHA] Referencias de cozimento incompletas.");
            return;
        }

        ResetarBoca(boca1);
        ResetarBoca(boca2);

        AtualizarProgresso();
    }

    private bool BocaValida(BocaFogao boca)
    {
        return boca != null &&
               boca.frigideira != null &&
               boca.preenchimento != null;
    }

    private void Update()
    {
        if (!configurado ||
            partidaEncerrada ||
            !interfaceCozinha.PartidaEmAndamento)
        {
            return;
        }

        AtualizarBoca(boca1, Time.deltaTime);

        if (!partidaEncerrada)
            AtualizarBoca(boca2, Time.deltaTime);
    }

    public void ClicarFrigideira1()
    {
        ClicarBoca(boca1);
    }

    public void ClicarFrigideira2()
    {
        ClicarBoca(boca2);
    }

    private void ClicarBoca(BocaFogao boca)
    {
        if (!isActiveAndEnabled ||
            !configurado ||
            partidaEncerrada ||
            !interfaceCozinha.PodeUsarFogao ||
            boca.queimado)
        {
            return;
        }

        if (!boca.cozinhando)
        {
            if (!mecanicaCorte.TentarEnviarIngrediente(
                out MecanicaCorteCozinha.Ingrediente enviado))
            {
                Debug.Log("[COZINHA] Nenhum ingrediente cortado disponivel.");
                return;
            }

            boca.ingrediente = enviado;
            boca.tempo = 0f;
            boca.cozinhando = true;

            boca.frigideira.sprite = enviado.cru;

            Debug.Log("[COZINHA] Cozinhando: " + enviado.nome);

            return;
        }

        if (boca.ingrediente == null)
            return;

        if (boca.tempo >= boca.ingrediente.TempoPronto &&
            boca.tempo < boca.ingrediente.TempoQueimar)
        {
            Debug.Log("[COZINHA] " +
                boca.ingrediente.nome + " retirado no ponto!");

            ResetarBoca(boca);

            ingredientesProntos++;

            AtualizarProgresso();

            if (ingredientesProntos >= mecanicaCorte.TotalIngredientes)
            {
                FinalizarPartida(true);
            }
        }
    }

    private void AtualizarBoca(BocaFogao boca, float delta)
    {
        if (!boca.cozinhando ||
            boca.queimado ||
            boca.ingrediente == null)
        {
            return;
        }

        boca.tempo += delta;

        AtualizarBarra(
            boca,
            Mathf.Clamp01(
                boca.tempo / boca.ingrediente.TempoQueimar));

        if (boca.tempo >= boca.ingrediente.TempoQueimar)
        {
            boca.queimado = true;
            boca.cozinhando = false;

            boca.frigideira.sprite =
                boca.ingrediente.queimado;

            boca.preenchimento.color =
                new Color32(237, 85, 85, 255);

            Debug.Log("[COZINHA] Queimou: " +
                boca.ingrediente.nome);

            FinalizarPartida(false);

            return;
        }

        if (boca.tempo >= boca.ingrediente.TempoPronto)
        {
            boca.frigideira.sprite =
                boca.ingrediente.noPonto;

            boca.preenchimento.color =
                new Color32(118, 182, 83, 255);
        }
        else if (boca.tempo >= boca.ingrediente.duracaoCru)
        {
            boca.frigideira.sprite =
                boca.ingrediente.cozinhando;

            boca.preenchimento.color =
                new Color32(233, 180, 64, 255);
        }
        else
        {
            boca.frigideira.sprite =
                boca.ingrediente.cru;

            boca.preenchimento.color =
                new Color32(164, 164, 164, 255);
        }
    }

    private void AtualizarBarra(
        BocaFogao boca, float progresso)
    {
        progresso = Mathf.Clamp01(progresso);

        RectTransform barra =
            boca.preenchimento.rectTransform;

        barra.anchorMin = Vector2.zero;

        barra.anchorMax =
            new Vector2(progresso, 1f);

        barra.offsetMin =
            new Vector2(4f, 4f);

        barra.offsetMax =
            new Vector2(
                Mathf.Lerp(4f, -4f, progresso), -4f);

        boca.preenchimento.enabled = progresso > 0f;
    }

    private void AtualizarProgresso()
    {
        textoProgresso.color = Color.white;

        textoProgresso.text =
            "Ingredientes prontos: " +
            ingredientesProntos + "/" +
            mecanicaCorte.TotalIngredientes;
    }

    private void FinalizarPartida(bool venceu)
    {
        if (partidaEncerrada)
            return;

        partidaEncerrada = true;

        if (venceu)
        {
            bool registrado =
                CooldownMinigames.TentarRegistrarVitoria(
                    TipoMinigame.Cozinhar,
                    minutosCooldown
                );

            if (!registrado)
            {
                Debug.LogWarning(
                    "[COZINHA] Nao foi possivel registrar o cooldown."
                );
            }

            textoProgresso.text = "RECEITA CONCLUIDA!";

            textoProgresso.color =
                new Color32(118, 182, 83, 255);

            Debug.Log("[COZINHA] VITORIA!");
        }
        else
        {
            textoProgresso.text = "ALIMENTO QUEIMADO!";

            textoProgresso.color =
                new Color32(237, 85, 85, 255);

            Debug.Log("[COZINHA] DERROTA!");
        }

        interfaceCozinha.MostrarResultado(venceu);
    }

    private void ResetarBoca(BocaFogao boca)
    {
        boca.tempo = 0f;
        boca.cozinhando = false;
        boca.queimado = false;
        boca.ingrediente = null;

        boca.frigideira.sprite = frigideiraVazia;

        boca.preenchimento.color =
            new Color32(118, 182, 83, 255);

        AtualizarBarra(boca, 0f);
    }
}
