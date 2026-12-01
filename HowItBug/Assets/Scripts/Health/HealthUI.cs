using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{

    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _healthText;
    [SerializeField] private Image _healthBar;
    [SerializeField] private Canvas _healthCanvas;

    private Health _health;

    private void Awake()
    {
        _health = GetComponentInParent<Health>();
        _health.OnHealthChanged += UpdateUI;
    }

    private void Start()
    {
        UpdateUI(_health.CurrentHealth.Value);
    }

    private void OnDestroy()
    {
        _health.OnHealthChanged -= UpdateUI;
    }

    private void UpdateUI(float currentHealth)
    {
        _nameText.text = _health.EntityName.Value.ToString();
        _healthBar.fillAmount = currentHealth / _health.MaxHealth.Value;
        _healthText.text = $"{currentHealth}/{_health.MaxHealth.Value}";
    }

    public void Show()
    {
        _healthCanvas.gameObject.SetActive(true);
    }

    public void Hide()
    {
        _healthCanvas.gameObject.SetActive(false);
    }

}
