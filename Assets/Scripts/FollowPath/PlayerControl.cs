using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.InputSystem;

namespace FollowPath
{
    public class PlayerControl : MonoBehaviour
    {
        [SerializeField] private InputActionReference tapAction;
        private CinemachineSplineCart _splineCart;
        private SplineAutoDolly.FixedSpeed _dolly;

        private float _initialSpeed;
        
        private void Awake()
        {
            _splineCart = GetComponent<CinemachineSplineCart>();
            
        }

        private void Start()
        {
            _dolly = _splineCart.AutomaticDolly.Method as SplineAutoDolly.FixedSpeed;
            if (_dolly != null) _initialSpeed = _dolly.Speed;
        }

        private void OnEnable()
        {
            tapAction.action.performed += OnTap;
            tapAction.action.canceled += OnRelease;
        }
        
        private void OnTap(InputAction.CallbackContext obj)
        {
            //print("Tapped");
            if (_dolly != null) _dolly.Speed = 0;
        }

        private void OnRelease(InputAction.CallbackContext obj)
        {
            //print("Released");
            if (_dolly != null) _dolly.Speed = _initialSpeed;
        }
        
        private void OnDisable()
        {
            tapAction.action.performed -= OnTap;
            tapAction.action.canceled -= OnRelease;
        }
    }
}
