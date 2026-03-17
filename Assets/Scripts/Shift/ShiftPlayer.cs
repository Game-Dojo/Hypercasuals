using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Shift
{
    public class ShiftPlayer : MonoBehaviour
    {
        [SerializeField] private InputActionReference swipeAction;

        private void Start()
        {
            swipeAction.action.performed += SwipePerformed;
        }

        private void SwipePerformed(InputAction.CallbackContext obj)
        {
            print("Swipe performed");
        }

        private void OnEnable()
        {
            swipeAction.action.Enable();
        }

        private void OnDisable()
        {
            swipeAction.action.Disable();
        }

        private void OnDestroy()
        {
            swipeAction.action.performed -= SwipePerformed;
        }
    }
}
