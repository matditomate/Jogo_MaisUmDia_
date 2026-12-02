
using TMPro;
using UnityEngine;

public class BalaoEstudo : MonoBehaviour
{
    [Header("Referência do texto")]
    [SerializeField] private TMP_Text fala;

    public string Palavra { get; private set; }

    public RectTransform Rect
    {
        get { return (RectTransform)transform; }
    }

    public void Configurar(string palavra)
    {
        Palavra = palavra;
        fala.text = palavra;
    }

    public void MoverPara(Vector2 destino, float velocidade, float delta)
    {
        Rect.anchoredPosition = Vector2.MoveTowards(
            Rect.anchoredPosition,
            destino,
            velocidade * delta
        );
    }
}