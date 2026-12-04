using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RawImage))]
public class MovimentoChaoVassoura : MonoBehaviour
{
    [Header("Tempo para uma textura atravessar a area visivel")]
    [SerializeField, Min(0.1f)] private float segundosParaCruzar = 8f;

    private RawImage imagem;

    private void Awake()
    {
        imagem = GetComponent<RawImage>();
    }

    private void OnEnable()
    {
        if (imagem == null)
            imagem = GetComponent<RawImage>();

        imagem.uvRect = new Rect(0f, 0f, 1f, 1f);
    }

    private void Update()
    {
        Rect uv = imagem.uvRect;
        uv.x = (uv.x + Time.deltaTime / segundosParaCruzar) % 1f;
        imagem.uvRect = uv;
    }
}
