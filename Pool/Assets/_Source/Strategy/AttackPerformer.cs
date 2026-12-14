using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Strategy
{
    public class AttackPerformer : MonoBehaviour
    {
        [SerializeField] private AttackContext attackContext;
        [SerializeField] private List<AttackStrategyBase> strategies = new();
        [SerializeField] private List<AttackButton> attackButtons = new();
        
        public event Action OnAttackStarted;
        public event Action OnAttackEnded;

        private int _сurrentIndex= -1;

        public event Action<int, AttackStrategyBase> StrategyChanged;

        private void Awake() => BindButtons();

        private void Start()
        {
            if (strategies.Count > 0) SelectAttack(0);
        }

        private void SelectAttack(int index)
        {
            if (index < 0 || index >= strategies.Count) return;
            _сurrentIndex = index;
            attackContext.SetStrategy(strategies[index]);
            RefreshButtonHighlights();
            StrategyChanged?.Invoke(index, strategies[index]);
        }

        public void PerformCurrentAttack()
        {
            attackContext.PerformAttack();
            OnAttackStarted?.Invoke();
            StartCoroutine(EndAttackDelayed());
        }
        
        private IEnumerator EndAttackDelayed()
        {
            yield return new WaitForSeconds(0.3f);
            OnAttackEnded?.Invoke();
        }

        private void BindButtons()
        {
            for (int i = 0; i < attackButtons.Count; i++)
            {
                int idx = i;
                attackButtons[i].Initialize(() => SelectAttack(idx), strategies[i].Name, strategies[i].AccentColor);
            }
        }

        private void RefreshButtonHighlights()
        {
            for (int i = 0; i < attackButtons.Count; i++)
                attackButtons[i].SetSelected(i == _сurrentIndex && i < strategies.Count);
        }
    }
}