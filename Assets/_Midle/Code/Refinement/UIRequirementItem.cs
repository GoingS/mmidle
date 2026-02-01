using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIRequirementItem : MonoBehaviour
{
    [SerializeField] private Image _iconImage;
    [SerializeField] private TMP_Text _quantityText;
    [SerializeField] private TMP_Text _nameText;

    [SerializeField] private Color _sufficientColor = Color.green;
    [SerializeField] private Color _insufficientColor = Color.red;

    public void Setup(RefineMaterialData material, int amountNeeded, int amountOwned, bool hasEnough)
    {
        if (_iconImage != null && material != null && material.Icon != null)
        {
            _iconImage.sprite = material.Icon;
            _iconImage.color = Color.white;
        }

        if (_quantityText != null)
        {
            _quantityText.text = $"{amountOwned}/{amountNeeded}";
            _quantityText.color = hasEnough ? _sufficientColor : _insufficientColor;
        }

        if (_nameText != null && material != null)
        {
            _nameText.text = material.ItemName;
        }
    }
}
