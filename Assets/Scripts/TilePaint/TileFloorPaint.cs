using UnityEngine;
using UnityEngine.Events;

namespace TilePaint
{
    public class TileFloorPaint : MonoBehaviour
    {
        [SerializeField] private Material swapMaterial;
        private bool _alreadySwapped = false;
        
        public UnityEvent gameOverEvent;
        public UnityEvent tileSwappedEvent;
        private void OnCollisionEnter(Collision other)
        {
            if (_alreadySwapped)
            {
                gameOverEvent?.Invoke();
                return;
            }
            
            _alreadySwapped = true;
            tileSwappedEvent?.Invoke();
            
            if (transform.TryGetComponent<MeshRenderer>(out var mesh))
                mesh.material = swapMaterial;
        }
    }
}
