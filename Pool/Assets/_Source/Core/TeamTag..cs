using UnityEngine;

namespace Core
{
    public class TeamTag : MonoBehaviour
    {
        [SerializeField] private Bullet.Team team;
        public Bullet.Team Team => team;
    }
}