using UnityEngine;
using UnityEngine.Serialization;

namespace Strategy
{
    public abstract class AttackStrategyBase : ScriptableObject, IAttackStrategy
    {

        [field:SerializeField] public string Name { get; private set; }
        [SerializeField] private string animationTrigger;
        private int _animationTriggerHash;
        [field:SerializeField] public Color AccentColor { get; private set; }

        public abstract void Perform(AttackContext context);
        
        protected int TriggerHash
        {
            get
            {
                if (_animationTriggerHash == 0 && !string.IsNullOrEmpty(animationTrigger))
                    _animationTriggerHash = Animator.StringToHash(animationTrigger);
                return _animationTriggerHash;
            }
        }
    }
}