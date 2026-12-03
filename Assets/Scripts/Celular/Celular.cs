using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Celular : MonoBehaviour
{

    [SerializeField] private GameObject inicio;
    [SerializeField] private Image fundoUI;
    [SerializeField] private Sprite[] fundos;
    [SerializeField] private GameObject telaDesbloq;
    [SerializeField] private Desbloquear scriptDesbloq;
    

    public void LigarTela()
    {
        inicio.SetActive(true);
        fundoUI.sprite = fundos[1];
    }

    public void DesligarTela()
    {
        inicio.SetActive(false);
        fundoUI.sprite = fundos[0];
    }

    public void TelaDesbloqueada()
    {
        if (inicio == null || telaDesbloq == null)
        {
            Debug.LogError("[CELULAR] Telas de bloqueio e de início não foram configuradas.", this);
            return;
        }

        inicio.SetActive(false);
        telaDesbloq.SetActive(true);
    }

    public IEnumerator DesbloquearAutomaticamente()
    {
        if (scriptDesbloq == null)
            scriptDesbloq = GetComponentInChildren<Desbloquear>(true);

        if (inicio == null || telaDesbloq == null || fundoUI == null ||
            fundos == null || fundos.Length < 2 || scriptDesbloq == null)
        {
            Debug.LogError("[CELULAR] Não foi possível desbloquear automaticamente: confira as telas, os fundos e o componente Desbloquear.", this);
            yield break;
        }

        LigarTela();
        yield return scriptDesbloq.DesbloquearAutomaticamente();
    }

    public void DesligarCelular()
    {
        telaDesbloq.SetActive(false);
        scriptDesbloq.tAtualDesbloq = 0f;
        scriptDesbloq.desbloqueando = false;
        fundoUI.sprite = fundos[0];
    }
}
