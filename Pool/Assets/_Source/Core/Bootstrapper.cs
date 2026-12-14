using System.Collections.Generic;
using Input;
using MVC;
using MVC.Health;
using MVC.Player;
using Pool;
using Strategy;
using Template;
using UnityEngine;

namespace Core
{
    public class Bootstrapper : MonoBehaviour
    {
        [Header("Prefabs")]
        [SerializeField] private Bullet bulletPrefab;
        [SerializeField] private Enemy1 enemy1Prefab;
        [SerializeField] private Enemy2 enemy2Prefab;
        [SerializeField] private Enemy3 enemy3Prefab;

        [Header("Scene Refs")]
        [SerializeField] private PlayerView playerView;
        [SerializeField] private HealthView playerHealthView;
        [SerializeField] private float playerMaxHealth = 100f;
        [SerializeField] private DamageableProxy playerDamageable;

        [SerializeField] private AttackContext attackContext;
        [SerializeField] private AttackPerformer attackPerformer;
        [SerializeField] private EnemyManager enemyManager;
        [SerializeField] private InputListener inputListener;

        private PlayerController _playerController;
        private HealthController _healthController;

        public IObjectPool<Bullet> BulletPool { get; private set; }

        private void Awake()
        {
            IFactory<Bullet> bulletFactory = new Factory<Bullet>(bulletPrefab);
            BulletPool = new ObjectPool<Bullet>(bulletFactory);

            
            var playerModel = new PlayerModel(playerMaxHealth);
            _playerController = new PlayerController(playerModel, playerView);
            _healthController = new HealthController(playerModel.Health, playerHealthView);
            
            playerDamageable.Initialize(_playerController);
            
            attackContext.Initialize(_playerController, BulletPool);
            inputListener.Initialize(_playerController, attackPerformer);
            
            var enemyPools = new List<IObjectPool<AEnemyBase>>
            {
                CreateEnemyPool(enemy1Prefab),
                CreateEnemyPool(enemy2Prefab),
                CreateEnemyPool(enemy3Prefab)
            };
            enemyManager.Initialize(enemyPools);
            
            AttackDebugDraw.Init(new Material(Shader.Find("Sprites/Default")));
        }

        private IObjectPool<AEnemyBase> CreateEnemyPool<T>(T prefab) where T : AEnemyBase
        {
            IFactory<AEnemyBase> factory = new Factory<AEnemyBase>(
                prefab, enemy => enemy.Initialize(BulletPool));

            return new ObjectPool<AEnemyBase>(factory);
        }

        private void OnDestroy()
        {
            _playerController?.Dispose();
            _healthController?.Dispose();
        }
    }
}