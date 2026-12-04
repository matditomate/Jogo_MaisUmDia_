using UnityEngine;
using UnityEngine.UI;

public class LimpezaSujeira : MonoBehaviour
{
    private Image imagemSujeira;
    [SerializeField] private float velocidadeLimpeza = 20f;
    [SerializeField] private GameObject canvasMinigame;

    [SerializeField] private TriggerPia scriptTrigger;
    private GameManager scriptCasa;

    [Header("Cooldown")]
    [SerializeField, Min(1)]
    private int minutosCooldown = 180;

    private bool finalizado;

    [Header("Sons do Minigame")]
    public AudioClip somEsponja;
    [SerializeField] private AudioSource fonteAgua;

    private void OnEnable()
    {
        finalizado = false;
        if (imagemSujeira == null)
            imagemSujeira = GetComponent<Image>();

        Color c = imagemSujeira.color;
        c.a = 1f;
        imagemSujeira.color = c;

        if (fonteAgua != null)
        {
            fonteAgua.Play();
        }
    }

    void Start()
    {
        imagemSujeira = GetComponent<Image>();
        Debug.Log("Velocidade de limpeza:" + velocidadeLimpeza);
        scriptCasa = Object.FindAnyObjectByType<GameManager>();
    }

    void Update()
    {
        if (Input.GetMouseButtonUp(0))
        {
            if (GameManager.instance.som != null)
            {
                GameManager.instance.som.PararLooping();
            }
        }
    }

    public void AoEsfregar()
    {
        if (Input.GetMouseButton(0))
        {
            if (somEsponja != null)
            {
                GameManager.instance.som.TocarLooping(somEsponja);
            }

            Color corAtual = imagemSujeira.color;
            corAtual.a -= velocidadeLimpeza * Time.deltaTime;
            imagemSujeira.color = corAtual;

            if (corAtual.a <= 0)
            {
                FinalizarMinigame();
            }
        }
    }

    void FinalizarMinigame()
    {
        if (finalizado)
            return;

        finalizado = true;

        CooldownMinigames.TentarRegistrarVitoria(
            TipoMinigame.LavarLouca,
            minutosCooldown
        );

        canvasMinigame.SetActive(false);
        Cursor.visible = true;

        GameManager.instance.statusRobin.AlterarEnergia(-2);
        GameManager.instance.statusRobin.AlterarDiversao(-1);
        GameManager.instance.tempo.AvancarHoras(0.5f);
        GameManager.instance.statusRobin.AlterarProgresso(3);

        DialogueManager.Instance.StartDialogue(
            "apos_lavar_louca"
        );

        velocidadeLimpeza /= 2;

        Debug.Log(
            "Velocidade de limpeza:" + velocidadeLimpeza
        );
    }

    private void OnDisable()
    {
        if (GameManager.instance.som != null)
        {
            GameManager.instance.som.PararLooping();
        }

        if (fonteAgua != null)
        {
            fonteAgua.Stop();
        }
    }

    void EventoSujaPia()
    {
        TriggerPia.minigameBloqueado = false;
        Debug.Log("A pia foi suja por um evento externo!");
    }
}
