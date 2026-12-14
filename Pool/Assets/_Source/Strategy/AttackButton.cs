using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Strategy
{
    [RequireComponent(typeof(Button))]
    public class AttackButton : MonoBehaviour
    {
        [SerializeField] private Image highlight;
        [SerializeField] private TextMeshProUGUI text;
        [SerializeField] private float alpha;

        private Button _button;
        private Action _onClick;
        private Color _accentColor; 
        private Color _normalColor;
        private void Awake() => _button = GetComponent<Button>();

        public void Initialize(Action onClick, string name, Color accent)
        {
            _onClick = onClick;
            _button.onClick.AddListener(() => _onClick?.Invoke());
            text.text = name;
            _accentColor = accent;
            _normalColor = new Color(accent.r, accent.g, accent.b, alpha);
        }

        public void SetSelected(bool selected)
            => highlight.color = selected ? _accentColor : _normalColor;
    }
}