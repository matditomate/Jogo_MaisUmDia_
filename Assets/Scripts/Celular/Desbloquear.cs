using System.Collections;
using UnityEngine;

public class Desbloquear : MonoBehaviour
{
    private Animator anim;
    private float tTotalDesbloq = 1f;
    public float tAtualDesbloq = 0f;
    public bool desbloqueando = false;
    private Celular scriptCel;
    private bool desbloqueioAutomatico;
    
    private void Awake()
    {
        if (!PrepararReferencias())
            Debug.LogError("[CELULAR] A digital precisa de um Animator e de um Celular no objeto pai.", this);
    }

    private bool PrepararReferencias()
    {
        if (scriptCel == null)
            scriptCel = GetComponentInParent<Celular>(true);

        if (anim == null)
            anim = GetComponent<Animator>();

        return scriptCel != null && anim != null;
    }

    void Update()
    {
        if (desbloqueioAutomatico || !PrepararReferencias())
            return;

        if (tAtualDesbloq <= tTotalDesbloq)
        {
            if (desbloqueando)
            {
                tAtualDesbloq += Time.deltaTime;
                anim.SetBool("desbloqueando", true);
            } 
            else
            {
                tAtualDesbloq = 0f;
                anim.SetBool("desbloqueando", false);
            }
        } 
        else
        {
            scriptCel.TelaDesbloqueada();
        }
    }

    public void OnPointerDownEffect()
    {
        if (desbloqueioAutomatico)
            return;

        desbloqueando = true;
    }

    public void OnPointerUpEffect()
    {
        if (desbloqueioAutomatico)
            return;

        desbloqueando = false;
    }

    public IEnumerator DesbloquearAutomaticamente()
    {
        if (desbloqueioAutomatico)
            yield break;

        if (!PrepararReferencias())
        {
            Debug.LogError("[CELULAR] Não foi possível animar o desbloqueio: Animator ou Celular ausente.", this);
            yield break;
        }

        desbloqueioAutomatico = true;
        desbloqueando = true;
        tAtualDesbloq = 0f;
        AnimatorUpdateMode modoAnterior = anim.updateMode;

        try
        {
            anim.updateMode = AnimatorUpdateMode.UnscaledTime;
            anim.SetBool("desbloqueando", true);

            while (tAtualDesbloq < tTotalDesbloq)
            {
                tAtualDesbloq += Time.unscaledDeltaTime;
                yield return null;
            }

            if (scriptCel != null)
                scriptCel.TelaDesbloqueada();
        }
        finally
        {
            desbloqueando = false;
            tAtualDesbloq = 0f;
            desbloqueioAutomatico = false;

            if (anim != null)
            {
                anim.SetBool("desbloqueando", false);
                anim.updateMode = modoAnterior;
            }
        }
    }
}
