using UnityEngine;

namespace MVC.Health
{
    public abstract class HealthView : MonoBehaviour
    {
        public abstract void DrawHealth(float current, float max);
    }
}