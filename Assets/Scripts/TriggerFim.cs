using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerFim : MonoBehaviour
{
    [SerializeField] private string nomeProximaFase;
    public AudioClip somFim;
    public void IrParaFim()
    {
        if (FadeManager.instance != null && FadeManager.instance.Ocupado)
            return;

        GameManager.instance.som.TocarSFX(somFim);
        FadeManager.TrocarCena(nomeProximaFase);
    }
}
