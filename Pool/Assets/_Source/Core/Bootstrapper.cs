using System.Collections.Generic;
using Input;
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

        [Header("Refs")]
        [SerializeField] private AttackContext attackContext;
        [SerializeField] private AttackPerformer attackPerformer;
        [SerializeField] private EnemyManager enemyManager;

        public IObjectPool<Bullet> BulletPool { get; private set; }

        private void Awake()
        {
            IFactory<Bullet> bulletFactory = new Factory<Bullet>(bulletPrefab);
            BulletPool = new ObjectPool<Bullet>(bulletFactory);
            attackContext.Initialize(BulletPool);
            
            var enemyPools = new List<IObjectPool<AEnemyBase>>
            {
                CreateEnemyPool(enemy1Prefab),
                CreateEnemyPool(enemy2Prefab),
                CreateEnemyPool(enemy3Prefab)
            };
            
            enemyManager.Initialize(enemyPools);
            
            var mat = new Material(Shader.Find("Sprites/Default"));
            AttackDebugDraw.Init(mat);
        }

        private IObjectPool<AEnemyBase> CreateEnemyPool<T>(T prefab) where T : AEnemyBase
        {
            IFactory<AEnemyBase> factory = new Factory<AEnemyBase>(prefab);
            var pool = new ObjectPool<AEnemyBase>(factory);
            
            for (int i = 0; i < 3; i++)
            {
                if (pool.TryGet(out var enemy))
                {
                    enemy.Initialize(BulletPool);
                    enemy.Deactivate();
                }
            }
            return pool;
        }
    }
}