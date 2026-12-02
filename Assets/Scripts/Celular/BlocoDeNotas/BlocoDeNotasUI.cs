using System.Collections.Generic;
using UnityEngine;

public class BlocoDeNotasUI : MonoBehaviour
{
    [Header("Referências da Lista")]
    [SerializeField] private Transform containerAnotacoes;
    [SerializeField] private ItemMissaoUI itemMissaoPrefab;

    private readonly List<ItemMissaoUI> itensInstanciados = new List<ItemMissaoUI>();

    private void OnEnable()
    {
        if (BlocoDeNotasManager.Instance != null)
        {
            BlocoDeNotasManager.Instance.OnMissoesAlteradas += AtualizarLista;
        }

        AtualizarLista();
    }

    private void OnDisable()
    {
        if (BlocoDeNotasManager.Instance != null)
        {
            BlocoDeNotasManager.Instance.OnMissoesAlteradas -= AtualizarLista;
        }
    }

    public void AtualizarLista()
    {
        if (containerAnotacoes == null || itemMissaoPrefab == null || BlocoDeNotasManager.Instance == null)
            return;

        // Remove itens antigos antes de recriar
        for (int i = itensInstanciados.Count - 1; i >= 0; i--)
        {
            if (itensInstanciados[i] != null)
                Destroy(itensInstanciados[i].gameObject);
        }
        itensInstanciados.Clear();

        List<MissaoBlocoNotasData> missoesHoje = BlocoDeNotasManager.Instance.ObterMissoesDisponiveisHoje();

        foreach (var missao in missoesHoje)
        {
            ItemMissaoUI novoItem = Instantiate(itemMissaoPrefab, containerAnotacoes);
            novoItem.Configurar(missao);
            itensInstanciados.Add(novoItem);
        }
    }
}