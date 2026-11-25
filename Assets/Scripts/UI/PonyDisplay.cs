using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PonyDisplay : MonoBehaviour
{
    [SerializeField] private Image _iconImage;
    [SerializeField] private TMP_Text _levelText;

    private string _ponyId;

    public string PonyId => _ponyId;

    public void Setup(PonyDefinition definition, int level)
    {
        _ponyId = definition.Id;
        _iconImage.sprite = definition.Icon;
        SetLevel(level);
    }

    public void SetLevel(int level)
    {
        _levelText.text = $"Lv. {level}";
    }
}
