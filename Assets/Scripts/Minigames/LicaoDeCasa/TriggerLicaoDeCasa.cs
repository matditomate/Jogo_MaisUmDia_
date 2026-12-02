
using UnityEngine;
using System.Collections;

public class TriggerLicaoDeCasa : MonoBehaviour
{
    [Header("Configurações de UI")]
    [SerializeField] private GameObject canvasTutorial;
    [SerializeField] private GameObject canvasMinigame;
    [SerializeField] private GameObject cafeDeitado;

    public static bool minigameBloqueado = false;

    [Header("Cursores")]
    [SerializeField] private Texture2D cursorInteracao;
    [SerializeField] private CursorCustom cursorMaoPadrao;

    private Vector2 hotspot = Vector2.zero;

    [Header("Sons do Minigame")]
    public AudioClip somEstudos;

    // NOVO: controle do tutorial
    private bool aguardandoTutorial = false;
    private bool transicaoEmAndamento = false;
    private int frameAberturaTutorial;

    private TutorialPanel tutorial;

    private void OnMouseEnter()
    {
        if (!minigameBloqueado &&
            CooldownMinigames.PodeJogar(TipoMinigame.LicaoDeCasa) &&
            !BloqueioInteracoesMinigame.HaMinigameAberto &&
            !CameraPanLateral.minigameAtivo &&
            !TutorialPanel.Bloqueando &&
            cursorInteracao != null)
        {
            Cursor.SetCursor(
                cursorInteracao,
                hotspot,
                CursorMode.Auto
            );
        }
    }

    private void OnMouseExit()
    {
        if (!BloqueioInteracoesMinigame.HaMinigameAberto &&
            !CameraPanLateral.minigameAtivo &&
            !TutorialPanel.Bloqueando)
        {
            if (cursorMaoPadrao != null)
                cursorMaoPadrao.AtivarCursor();
            else
                Cursor.SetCursor(
                    null,
                    Vector2.zero,
                    CursorMode.Auto
                );
        }
    }

    private void OnMouseDown()
    {
        AbrirPanel();
    }

    // NOVO: detecta qualquer tecla durante o tutorial
    private void Update()
    {
        if (!aguardandoTutorial)
            return;

        if (!TutorialPanel.Aberto)
            return;

        if (tutorial == null ||
            !canvasTutorial.activeInHierarchy)
            return;

        // Impede que o clique de abertura
        // feche o tutorial imediatamente
        if (Time.frameCount <= frameAberturaTutorial)
            return;

        // O clique esquerdo já é tratado
        // pelo próprio TutorialPanel
        if (Input.anyKeyDown &&
            !Input.GetMouseButtonDown(0))
        {
            tutorial.gameObject.SendMessage(
                "Fechar",
                SendMessageOptions.RequireReceiver
            );
        }
    }

    // ALTERADO: agora abre primeiro o tutorial
    public void AbrirPanel()
    {
        if (!RotinaRobin.PodeIniciarMinigame())
        {
            return;
        }

        if (!CooldownMinigames.PodeJogar(TipoMinigame.LicaoDeCasa))
        {
            return;
        }

        if (minigameBloqueado ||
            aguardandoTutorial ||
            transicaoEmAndamento)
            return;

        if (TutorialPanel.Bloqueando ||
            BloqueioInteracoesMinigame.HaMinigameAberto ||
            CameraPanLateral.minigameAtivo)
            return;

        if (canvasTutorial == null ||
            canvasMinigame == null)
        {
            Debug.LogError(
                "Configure os painéis de lição de casa!"
            );
            return;
        }

        tutorial = canvasTutorial.GetComponent<TutorialPanel>();

        if (tutorial == null)
        {
            Debug.LogError(
                "TutorialPanel não encontrado!"
            );
            return;
        }

        aguardandoTutorial = true;
        frameAberturaTutorial = Time.frameCount;

        Cursor.SetCursor(
            null,
            Vector2.zero,
            CursorMode.Auto
        );

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        // Abre o tutorial utilizando o script original
        tutorial.Mostrar();
    }

    // NOVO: chamado pelo evento aoFinalizar
    public void AoFinalizarTutorial()
    {
        if (!aguardandoTutorial ||
            transicaoEmAndamento)
            return;

        aguardandoTutorial = false;
        transicaoEmAndamento = true;

        StartCoroutine(AguardarFimTutorial());
    }

    // NOVO: aguarda o desbloqueio do tutorial
    private IEnumerator AguardarFimTutorial()
    {
        yield return null;

        while (TutorialPanel.Bloqueando)
        {
            yield return null;
        }

        AbrirMinigame();

        transicaoEmAndamento = false;
    }

    // NOVO: abre efetivamente o minijogo
    private void AbrirMinigame()
    {
        if (minigameBloqueado)
            return;

        if (!BloqueioInteracoesMinigame.TentarAbrir(canvasMinigame, TipoMinigame.LicaoDeCasa))
        {
            Debug.LogWarning(
                "Não foi possível abrir o minijogo."
            );
            return;
        }

        Cursor.SetCursor(
            null,
            Vector2.zero,
            CursorMode.Auto
        );

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        if (cafeDeitado != null)
            cafeDeitado.SetActive(false);

        if (cursorMaoPadrao != null)
            cursorMaoPadrao.AtivarCursor();

        if (somEstudos != null)
        {
            GameManager.instance.som.TocarLooping(
                somEstudos
            );
        }
    }

    // MANTIDO: fechamento do minijogo
    public void FecharPanel()
    {
        if (canvasMinigame == null ||
            !canvasMinigame.activeInHierarchy)
            return;

        if (cursorMaoPadrao != null)
            cursorMaoPadrao.AtivarCursor();

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        if (cafeDeitado != null)
            cafeDeitado.SetActive(true);

        if (somEstudos != null &&
            GameManager.instance.som != null)
        {
            GameManager.instance.som.PararLooping();
        }

        canvasMinigame.SetActive(false);
    }
}
