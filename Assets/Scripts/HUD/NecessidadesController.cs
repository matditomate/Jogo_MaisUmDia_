using UnityEngine;
using UnityEngine.UI;

public class NecessidadeController : MonoBehaviour
{

    [SerializeField] private Image necessidadeUIBar;
    [SerializeField] private string objeto;
    [SerializeField] private string necessidade;

    private bool barraInicializada;
    private float velocidadeBarra;

    private void OnEnable()
    {
        barraInicializada = false;
        velocidadeBarra = 0f;
    }

    //Códigos de cores para as barras:
    private string verde = "#66C67D";
    private string amarelo = "#EDB144";
    private string vermelho = "#E43636";

    void Update()
    {
        AlterarBarra();
    }

    void AlterarBarra()
    {
        var dados = DataManager.instance;
        if (dados == null || necessidadeUIBar == null)
            return;

        int? valor = PegarValor(dados);
        if (!valor.HasValue)
            return;

        float valorNecessidade = valor.Value;
        bool barraAnsiedade = objeto == "Robin" && necessidade == "ansiedade";
        if (barraAnsiedade && RitmoSpawner.TentarObterAnsiedadeVisual(out float previaAnsiedade))
            valorNecessidade = previaAnsiedade;

        float preenchimento = Mathf.Clamp01(TamanhoBarra(valorNecessidade));
        if (barraAnsiedade && barraInicializada && Time.unscaledDeltaTime > 0f)
        {
            necessidadeUIBar.fillAmount = Mathf.SmoothDamp(necessidadeUIBar.fillAmount,
                preenchimento, ref velocidadeBarra, 0.12f, Mathf.Infinity, Time.unscaledDeltaTime);
        }
        else
        {
            necessidadeUIBar.fillAmount = preenchimento;
        }

        barraInicializada = true;
        necessidadeUIBar.color = CorBarra(valorNecessidade);
    }

    int? PegarValor(DataManager dados)
    {
        return (objeto, necessidade) switch
        {
            ("Robin", "fome") => dados.saciedadeRobin,
            ("Robin", "higiene") => dados.higieneRobin,
            ("Robin", "energia") => dados.energiaRobin,
            ("Robin", "diversao") => dados.diversaoRobin,
            ("Robin", "ansiedade") => dados.ansiedadeRobin,
            ("Casa", "aguaPlanta") => dados.aguaPlanta,
            ("Cafe", "fome") => dados.saciedadeCafe,
            ("Cafe", "atencao") => dados.atencaoCafe,
            _ => null
        };
    }

    //Calcular a porcentagem do tamanho da barra
    float TamanhoBarra(float valorNecessidade)
    {
        float porcentagem;

        if(valorNecessidade >= 5)
        {
            porcentagem = (valorNecessidade + 0.1f)/10f;
        }
        else
        {
            porcentagem = (valorNecessidade - 0.1f)/10f;
        }

        return porcentagem;
    }

    //Mudar a cor da barra dependendo do status
    Color CorBarra(float valorNecessidade)
    {
        string corHex;

        if(necessidade != "ansiedade")
        {
            if(valorNecessidade >= 8)
            {
                corHex = verde;
            } else if(valorNecessidade >= 4)
            {
                corHex = amarelo;
            } else
            {
                corHex = vermelho;
            }
        }
        else
        {
            if(valorNecessidade >= 8)
            {
                corHex = vermelho;
            } else if(valorNecessidade >= 4)
            {
                corHex = amarelo;
            } else
            {
                corHex = verde;
            }
        }
        
        if(ColorUtility.TryParseHtmlString(corHex, out Color cor))
        {
            return cor;
        }

        return Color.white;
    }
}
