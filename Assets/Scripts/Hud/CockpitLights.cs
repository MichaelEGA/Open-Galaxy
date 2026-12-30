using System.Collections;
using UnityEngine;

public class CockpitEmissionSwapper : MonoBehaviour
{
    [Header("Material Settings")]
    [Tooltip("Index of the material on the cockpit's MeshRenderer.")]
    public int materialIndex = 0;

    [Header("Emission Textures & Color")]
    public Texture[] emissionTextures;
    [ColorUsage(true, true)] // Must be non-black so the texture's glow is visible
    public Color emissionTint = Color.white * 2f;

    [Header("Timing (Seconds)")]
    public float minInterval = 0.5f;
    public float maxInterval = 3.0f;

    [Tooltip("Prevent picking the exact same texture twice in a row.")]
    public bool avoidImmediateRepeat = true;

    private Material targetMaterial;
    private int currentIndex = -1;

    void Start()
    {
        Renderer meshRenderer = GetComponent<Renderer>();

        if (meshRenderer == null)
        {
            meshRenderer = GetComponentInChildren<Renderer>();
        }

        if (meshRenderer != null && materialIndex < meshRenderer.materials.Length && emissionTextures.Length > 0)
        {
            targetMaterial = meshRenderer.materials[materialIndex];

            // Enable emission and set the base tint/intensity
            targetMaterial.EnableKeyword("_EMISSION");
            targetMaterial.SetColor("_EmissionColor", emissionTint);

            StartCoroutine(SwapTextureRoutine());
        }
        else
        {
            Debug.LogWarning("Missing Renderer, invalid Material Index, or empty Texture array on " + gameObject.name);
        }
    }

    IEnumerator SwapTextureRoutine()
    {
        while (true)
        {
            int nextIndex = GetNextTextureIndex();
            currentIndex = nextIndex;

            // Swap the emission texture
            targetMaterial.SetTexture("_EmissionMap", emissionTextures[currentIndex]);

            float waitTime = Random.Range(minInterval, maxInterval);
            yield return new WaitForSeconds(waitTime);
        }
    }

    private int GetNextTextureIndex()
    {
        if (emissionTextures.Length <= 1 || !avoidImmediateRepeat)
            return Random.Range(0, emissionTextures.Length);

        int newIndex = Random.Range(0, emissionTextures.Length - 1);
        if (newIndex >= currentIndex)
            newIndex++;

        return newIndex;
    }

    void OnDestroy()
    {
        if (targetMaterial != null)
            Destroy(targetMaterial);
    }
}
