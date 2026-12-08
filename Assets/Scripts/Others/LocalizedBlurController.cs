
using UnityEngine;

public class LocalizedBlurController : MonoBehaviour
{
    public Material blurMaterial;

    [Range(0f, 5f)]
    public float blurStrength = 2.5f;

    [Range(0.01f, 0.5f)]
    public float blurRadius = 0.15f;

    public float transitionSpeed = 5f;

    private float currentBlur = 0f;
    private float targetBlur = 0f;

    void Update()
    {
        currentBlur = Mathf.MoveTowards(
            currentBlur,
            targetBlur,
            transitionSpeed * Time.deltaTime
        );

        if (blurMaterial != null)
        {
            blurMaterial.SetFloat(
                "_BlurAmount",
                currentBlur
            );

            blurMaterial.SetFloat(
                "_BlurRadius",
                blurRadius
            );
        }
    }

    public void UpdateBlurPosition(Vector3 viewportPosition)
    {
        if (blurMaterial == null)
            return;

        blurMaterial.SetVector(
            "_BlurCenter",
            new Vector4(
                viewportPosition.x,
                viewportPosition.y,
                0f,
                0f
            )
        );

        targetBlur = blurStrength;
    }

    public void StopBlur()
    {
        targetBlur = 0f;
    }
}
