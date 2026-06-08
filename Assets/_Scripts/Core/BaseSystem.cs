using UnityEngine;

namespace Evolucion.Core
{
    public abstract class BaseSystem : MonoBehaviour
    {
        public virtual void Init() { }
        public virtual void Tick() { }
        public virtual void Cleanup() { }
    }
}
