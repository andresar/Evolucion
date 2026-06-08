using UnityEngine;

namespace Evolucion.Core
{
    public abstract class BaseUIWidget : MonoBehaviour
    {
        public virtual void Show() { gameObject.SetActive(true); }
        public virtual void Hide() { gameObject.SetActive(false); }
        public virtual void Refresh() { }
    }
}
