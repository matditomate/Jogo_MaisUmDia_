using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FadeManager : MonoBehaviour
{
    public static FadeManager instance;

    [SerializeField] private CanvasGroup fadeCanvasGroup;

    public bool Ocupado { get; private set; }

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void IrParaCena(string nomeCena, float duracao)
    {
        if (Ocupado) return;
        StartCoroutine(RotinaTransicao(nomeCena, duracao));
    }

    private IEnumerator RotinaTransicao(string nomeCena, float duracao)
    {
        Ocupado = true;
        fadeCanvasGroup.blocksRaycasts = true;

        yield return Fade(0f, 1f, duracao);

        AsyncOperation operacao = SceneManager.LoadSceneAsync(nomeCena);
        yield return operacao;

        // Espera o Start() da nova cena posicionar o Robin na porta de destino
        yield return null;
        yield return new WaitForSecondsRealtime(0.1f);

        yield return Fade(1f, 0f, duracao);

        fadeCanvasGroup.blocksRaycasts = false;
        Ocupado = false;
    }

    private IEnumerator Fade(float de, float para, float duracao)
    {
        float tempo = 0f;
        while (tempo < duracao)
        {
            tempo += Time.unscaledDeltaTime;
            fadeCanvasGroup.alpha = Mathf.Lerp(de, para, tempo / duracao);
            yield return null;
        }
        fadeCanvasGroup.alpha = para;
    }
}