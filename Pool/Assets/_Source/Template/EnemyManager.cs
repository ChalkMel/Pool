using System.Collections.Generic;
using Pool;
using Strategy;
using UnityEngine;

namespace Template
{
    public class EnemyManager : MonoBehaviour
    {
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private AttackPerformer attackPerformer;

        private List<IObjectPool<AEnemyBase>> _pools;
        private AEnemyBase _currentEnemy;
        private int _currentIndex = -1;

        public void Initialize(List<IObjectPool<AEnemyBase>> pools)
        {
            _pools = pools;
            attackPerformer.StrategyChanged += OnPlayerStrategyChanged;
            attackPerformer.OnAttackStarted += OnPlayerAttackStarted;
            attackPerformer.OnAttackEnded += OnPlayerAttackEnded;
        }

        private void OnPlayerStrategyChanged(int index, IAttackStrategy strategy)
        {
            SwitchEnemy();
        }

        private void SwitchEnemy()
        {
            if (_currentEnemy != null)
            {
                _currentEnemy.OnDeath -= HandleEnemyDeath;
                if (_currentEnemy.gameObject.activeSelf)
                    _currentEnemy.Deactivate();
                _currentEnemy = null;
            }

            SpawnNextEnemy();
        }

        private void SpawnNextEnemy()
        {
            if (_pools == null || _pools.Count == 0) return;

            _currentIndex = (_currentIndex + 1) % _pools.Count;

            if (_pools[_currentIndex].TryGet(out AEnemyBase newEnemy))
            {
                _currentEnemy = newEnemy;
                _currentEnemy.transform.position = spawnPoint.position;
            
                _currentEnemy.OnDeath += HandleEnemyDeath; 
                _currentEnemy.Activate();
            }
        }
    
        private void HandleEnemyDeath(AEnemyBase deadEnemy)
        {
            if (_currentEnemy == deadEnemy)
            {
                _currentEnemy.OnDeath -= HandleEnemyDeath;
                _currentEnemy = null;
            
                SpawnNextEnemy(); 
            }
        }

        private void OnPlayerAttackStarted()
        {
            if (_currentEnemy is Enemy3 enemy3) enemy3.SyncAttack();
        }

        private void OnPlayerAttackEnded()
        {
            if (_currentEnemy is Enemy3 enemy3) enemy3.SyncIdle();
        }

        private void OnDestroy()
        {
            attackPerformer.StrategyChanged -= OnPlayerStrategyChanged;
            attackPerformer.OnAttackStarted -= OnPlayerAttackStarted;
            attackPerformer.OnAttackEnded -= OnPlayerAttackEnded;
        
            if (_currentEnemy != null)
                _currentEnemy.OnDeath -= HandleEnemyDeath;
        }
    }
}