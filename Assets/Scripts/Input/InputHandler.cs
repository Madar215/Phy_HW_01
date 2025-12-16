using UnityEngine;
using UnityEngine.InputSystem;

namespace Input {
    public class InputHandler : MonoBehaviour {
        [Header("Refs")] 
        [SerializeField] private Camera mainCamera;
        [SerializeField] private Rigidbody rb;
        
        [Header("Layer Masks")]
        [SerializeField] private LayerMask ballLayer;
        [SerializeField] private LayerMask groundLayer;

        [Header("Forces")] 
        [SerializeField] private float maxShootingForce = 15f;
        
        // Input
        private PlayerControls _playerControls;
        
        // Mouse Positions
        private Vector2 _clickMousePos;
        private Vector2 _releaseMousePos;

        private bool _wasHit;

        private Vector3 _hitPoint;

        private void OnEnable() {
            _playerControls = new PlayerControls();
            _playerControls.Player.Click.started += OnClick;
            _playerControls.Player.Click.canceled += OnRelease;
            _playerControls.Enable();
        }

        private void OnDisable() {
            _playerControls.Player.Click.started -= OnClick;
            _playerControls.Player.Click.canceled -= OnRelease;
            _playerControls.Disable();
        }

        private void OnClick(InputAction.CallbackContext ctx) {
            _clickMousePos = _playerControls.Player.MousePos.ReadValue<Vector2>();

            Ray ray = mainCamera.ScreenPointToRay(_clickMousePos);

            if (Physics.Raycast(ray, out RaycastHit raycastHit, 300f, ballLayer)) {
                _hitPoint = raycastHit.point;
                _wasHit = true;
            }
        }

        private void OnRelease(InputAction.CallbackContext ctx) {
            if (!_wasHit) return;
            
            _releaseMousePos = _playerControls.Player.MousePos.ReadValue<Vector2>();
            var delta = _clickMousePos - _releaseMousePos;

            var temp = delta;
            temp.x= Mathf.Min(delta.x / 10f, maxShootingForce);
            temp.y = Mathf.Min(delta.y / 10f, maxShootingForce);
            delta = temp;
            
            rb.AddForceAtPosition(new Vector3(delta.x,0f,delta.y),
                _hitPoint, ForceMode.Impulse);
            
            _wasHit = false;
        }
    }
}
