using UnityEngine;

public class AnaglyphBlit : MonoBehaviour
{
    [SerializeField] private Material anaglyphMaterial;
    [SerializeField] private RenderTexture leftTexture;
    [SerializeField] private RenderTexture rightTexture;

    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        anaglyphMaterial.SetTexture("_MainTex", leftTexture);
        anaglyphMaterial.SetTexture("_RightTex", rightTexture);

        Graphics.Blit(leftTexture, destination, anaglyphMaterial);
    }
}