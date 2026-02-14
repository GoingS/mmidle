using UnityEngine;
using TMPro;
using DG.Tweening;

public class FloatingText : MonoBehaviour
{
    [SerializeField] private TMP_Text textComponent;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private float rotationAngle = 15f; 

    private Color _startColor;

    private void Awake()
    {
        if (textComponent == null) textComponent = GetComponent<TMP_Text>();
    }

    public void Init(float damageAmount, TMP_FontAsset font, Color color)
    {
        if (font != null) textComponent.font = font; // Set font if provided
        
        textComponent.color = color;

        textComponent.text = Mathf.RoundToInt(damageAmount).ToString();

        // Scale based on damage. 
        float finalScale = transform.localScale.x;

        transform.localScale = Vector3.zero;
        transform.localRotation = Quaternion.Euler(0, 0, Random.Range(-rotationAngle, rotationAngle));


        Sequence mySequence = DOTween.Sequence();

        // 1. Pop up (Scale 0 -> target)
        mySequence.Append(transform.DOScale(finalScale * 1.5f, 0.15f).SetEase(Ease.OutBack));

        // 2. Settle (Scale target * 1.5 -> target)
        mySequence.Append(transform.DOScale(finalScale, 0.1f));

        // 3. Move Up and Fade Out in parallel
        mySequence.Append(transform.DOMoveY(transform.position.y + moveSpeed, fadeDuration).SetEase(Ease.OutSine));
        mySequence.Join(textComponent.DOFade(0, fadeDuration).SetEase(Ease.InQuad));

        // 4. Kill
        mySequence.OnComplete(() => Destroy(gameObject));
    }
}
