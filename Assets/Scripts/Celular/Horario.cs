using UnityEngine;
using TMPro;

public class Horario : MonoBehaviour
{
    private static string horarioTexto;
    private static string diaTexto;
    private static string[] diasSemana = new string[] { "Segunda-feira", "Terça-feira", "Quarta-feira", "Quinta-feira", "Sexta-feira", "Sábado", "Domingo"};
    [SerializeField] private TextMeshProUGUI horaIniTMPro;
    [SerializeField] private TextMeshProUGUI horaDesbloqTMPro;
    [SerializeField] private TextMeshProUGUI diaTMPro;

    void Start()
    {
        AlterarTextos();
    }

    void OnEnable()
    {
        GameManager.OnHorarioMudou += AlterarTextos;
    }

    void OnDisable()
    {
        GameManager.OnHorarioMudou -= AlterarTextos;
    }

    public void CalculoHorario()
    {
        float horario = GameManager.instance.tempo.Horas;
        int horas = (int)horario;
        int segundos = (int)((horario - horas) * 60f);
        horarioTexto = string.Format("{0:D2}:{1:D2}", horas, segundos);
    }

    public void AlterarTextos()
    {
        CalculoHorario();
        horaIniTMPro.text = horarioTexto;
        horaDesbloqTMPro.text = horarioTexto;
        int dia = GameManager.instance.tempo.Dia;
        diaTexto = string.Format("{0}, {1}", diasSemana[(dia - 1) % diasSemana.Length], dia);
        diaTMPro.text = diaTexto;
    }
}
