using UnityEngine;
using UnityEngine.InputSystem;

namespace TilePaint
{
    public class SphereController : MonoBehaviour
    {
        [SerializeField] private float sphereVelocity = 5.0f;
        [SerializeField] private InputActionReference moveAction;

        private Rigidbody _rb;
        private Vector3 _moveVector;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
        }

        private void Update()
        {
            var inputDir = moveAction.action.ReadValue<Vector2>();
            _moveVector = new Vector3(inputDir.x, 0, inputDir.y);
        }

        private void FixedUpdate()
        {
            _rb.linearVelocity = _moveVector * sphereVelocity;
        }
    }
}
