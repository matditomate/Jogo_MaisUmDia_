using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    [Header("Configurações de Cena")]
    [SerializeField] private string nomeDaCenaJogo;

    [Header("Itens do Menu para Esconder")]
    [SerializeField] private GameObject[] objetosMenuParaEsconder;

    [Header("Efeito de Transição")]
    [SerializeField] private GameObject fadePanelObject;
    [SerializeField] private Animator fadeAnimator;
    [SerializeField] private float tempoDoFade = 1f;

    [Header("Aviso de Conteúdo Sensível")]
    [SerializeField] private GameObject ObjectAvisoSensivel;
    [SerializeField] private float tempoExibicaoAviso = 10f;

    [Header("Tutorial de Controles")]
    [SerializeField] private GameObject objectTutorialControles;
    [SerializeField] private float tempoExibicaoTutorial = 5f;

    [Header("Configurações de Áudio")]
    [SerializeField] private AudioSource musicaMenu;

    private bool iniciandoJogo;

    private void Start()
    {
        if (ObjectAvisoSensivel != null)
            ObjectAvisoSensivel.SetActive(false);

        if (objectTutorialControles != null)
            objectTutorialControles.SetActive(false);

        if (fadePanelObject != null)
            fadePanelObject.SetActive(false);
    }

    public void Jogar()
    {
        if (iniciandoJogo) return;
        iniciandoJogo = true;
        StartCoroutine(TransicaoComAviso());
    }

    public void SairDoJogo()
    {
        Debug.Log("O jogador clicou em Sair!");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private IEnumerator TransicaoComAviso()
    {
        // 1. Escurece a tela para trocar do menu para o aviso sensível
        if (fadePanelObject != null)
            fadePanelObject.SetActive(true);

        if (fadeAnimator != null)
        {
            fadeAnimator.Play("FadeIn");
            yield return new WaitForSeconds(tempoDoFade);
        }

        // Com a tela coberta pelo fade, ativa o aviso e esconde os itens do menu sem o jogador notar
        if (ObjectAvisoSensivel != null)
            ObjectAvisoSensivel.SetActive(true);

        DefinirEstadoObjetosMenu(false);

        // Clareia para mostrar o aviso
        if (fadeAnimator != null)
        {
            fadeAnimator.Play("FadeOut");
            yield return new WaitForSeconds(tempoDoFade);
        }

        if (fadePanelObject != null)
            fadePanelObject.SetActive(false);

        // 2. Espera o tempo de leitura do aviso
        yield return new WaitForSeconds(tempoExibicaoAviso);

        // 3. Escurece para fechar o aviso e preparar o tutorial de controles
        if (fadePanelObject != null)
            fadePanelObject.SetActive(true);

        if (fadeAnimator != null)
        {
            fadeAnimator.Play("FadeIn");
            yield return new WaitForSeconds(tempoDoFade);
        }

        if (ObjectAvisoSensivel != null)
            ObjectAvisoSensivel.SetActive(false);

        if (objectTutorialControles != null)
            objectTutorialControles.SetActive(true);

        // Clareia para revelar o tutorial de controles
        if (fadeAnimator != null)
        {
            fadeAnimator.Play("FadeOut");
            yield return new WaitForSeconds(tempoDoFade);
        }

        if (fadePanelObject != null)
            fadePanelObject.SetActive(false);

        // 4. Tempo para o jogador ler o tutorial de controles
        if (objectTutorialControles != null)
        {
            yield return new WaitForSeconds(tempoExibicaoTutorial);
        }

        // 5. Fade out da música e escurecimento final para trocar de cena
        if (musicaMenu != null)
            StartCoroutine(FadeOutMusica(musicaMenu, tempoDoFade));

        if (fadePanelObject != null)
            fadePanelObject.SetActive(true);

        if (fadeAnimator != null)
        {
            fadeAnimator.Play("FadeIn");
            yield return new WaitForSeconds(1.5f);
        }

        if (objectTutorialControles != null)
            objectTutorialControles.SetActive(false);

        if (FadeManager.instance != null && !string.IsNullOrEmpty(nomeDaCenaJogo))
        {
            FadeManager.instance.IrParaCena(nomeDaCenaJogo, tempoDoFade);
        }
        else if (!string.IsNullOrEmpty(nomeDaCenaJogo))
        {
            SceneManager.LoadScene(nomeDaCenaJogo);
        }
    }

    private void DefinirEstadoObjetosMenu(bool ativo)
    {
        if (objetosMenuParaEsconder == null) return;

        foreach (GameObject obj in objetosMenuParaEsconder)
        {
            if (obj != null)
                obj.SetActive(ativo);
        }
    }

    private IEnumerator FadeOutMusica(AudioSource audioSource, float duracao)
    {
        float volumeInicial = audioSource.volume;
        float tempoMapeado = 0f;

        while (tempoMapeado < duracao)
        {
            tempoMapeado += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(volumeInicial, 0f, tempoMapeado / duracao);
            yield return null;
        }

        audioSource.volume = 0f;
        audioSource.Stop();
    }
}