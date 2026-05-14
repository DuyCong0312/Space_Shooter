using UnityEngine;

public class FlashSprite : MonoBehaviour
{
    [SerializeField] private float flashDecaySpeed = 5f;
    private SpriteRenderer sr;
    private MaterialPropertyBlock materialPropertyBlock;
    private float flashFactor;

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        materialPropertyBlock = new MaterialPropertyBlock();
    }

    private void Update()
    {
        if (flashFactor <= 0) return;

        flashFactor = Mathf.Lerp(flashFactor, 0f, Time.deltaTime * flashDecaySpeed);

        if (flashFactor < 0.01f)
        {
            flashFactor = 0f;
        }

        ApplyFlashFactor();
    }

    public void Flash()
    {
        flashFactor = 1f;
        ApplyFlashFactor();
    }

    private void ApplyFlashFactor()
    {
        sr.GetPropertyBlock(materialPropertyBlock);
        materialPropertyBlock.SetFloat("_FlashFactor", flashFactor);
        sr.SetPropertyBlock(materialPropertyBlock);
    }
} 
