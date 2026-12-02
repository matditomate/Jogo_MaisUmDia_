using System;
using UnityEngine;

[Serializable]
public class MissaoBlocoNotasData
{
    public string id;
    public string nomeExibicao;
    [TextArea(1, 3)]
    public string mensagemNotificacao;
    public bool disponivelNoDia1 = true;

    [Header("Estado do Dia Atual")]
    public bool notificarHoje;
    public bool jaNotificou;
    public bool concluidaHoje;
}