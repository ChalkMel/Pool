using TMPro;
using UnityEngine;

namespace MVC.Health
{
    public class PlayerHealthView : HealthView
    {
        [SerializeField] private TextMeshProUGUI healthText;

        public override void DrawHealth(float current, float max)
        {
            if (healthText != null)
                healthText.text = $"{Mathf.CeilToInt(current)}";
        }
    }
}