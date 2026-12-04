using UnityEngine;

public class AnsiedadeAnim : MonoBehaviour
{
    private Animator anim;
    [SerializeField] private AudioClip somAnsiedade;
    private bool emCrise = false;
    public GameObject minigame;
    public GameObject celular;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    public void AtualizarEstadoAnsiedade()
    {
        Debug.Log("O valor atual da ansiedade do Robin é: " + DataManager.instance.ansiedadeRobin);
        if (anim == null) 
        {
            anim = GetComponent<Animator>();
        }

        int ansiedade = DataManager.instance.ansiedadeRobin;
        anim.SetBool("emAtaque", ansiedade >= GameManager.LIMIAR_EFEITO_ANSIEDADE);

        bool criseAtual = ansiedade >= GameManager.LIMIAR_CRISE_ANSIEDADE;
        // Fecha o celular antes de reservar a crise, liberando seu bloqueio
        // sem desativar permanentemente o objeto que o controla.
        if (criseAtual && !emCrise && celular != null)
            celular.SetActive(false);

        if (minigame != null && minigame.activeSelf != criseAtual)
            minigame.SetActive(criseAtual);

        // O minigame e o celular respondem somente à mudança do estado de crise.
        if (criseAtual == emCrise)
            return;

        emCrise = criseAtual;
        if (emCrise)
        {
            if (somAnsiedade != null)
            {
                GameManager.instance.som.TocarLooping(somAnsiedade);
            }
        }
        else
        {
            if (somAnsiedade != null)
            {
                GameManager.instance.som.PararLooping();
            }

            if (celular != null)
                celular.SetActive(true);
        }
    }
}
