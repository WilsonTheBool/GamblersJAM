
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.GameFidgets
{
    internal class PhysicsArm: MonoBehaviour
    {

        [SerializeField] private float maxRaycastDistance = 100f;


        [SerializeField] private float dragForce = 600f;

        [SerializeField] private float maxDragDistance = 2f;

        [SerializeField] public float dragDamping = 10f;

        [SerializeField] private LayerMask draggableLayers = -1;

        [SerializeField] private InputActionReference dragAction;

        private Camera _camera;
        private Rigidbody2D _selectedRigidbody;
        private GameObject _selectedObject;
        private Vector2 _grabOffset;
        private float _grabDistance;

        private bool _isDragging;

        private void Awake()
        {
            if(_camera == null)
            _camera = GetComponentInParent<Camera>();
        }

        private void OnEnable()
        {
            if (dragAction != null)
            {
                dragAction.action.Enable();
                dragAction.action.started += OnDragStarted;
                dragAction.action.canceled += OnDragCanceled;
            }
        }

        private void OnDisable()
        {
            if (dragAction != null)
            {
                dragAction.action.started -= OnDragStarted;
                dragAction.action.canceled -= OnDragCanceled;
                dragAction.action.Disable();
            }
        }

        private void OnDragStarted(InputAction.CallbackContext context)
        {
            TrySelectObject();
        }

        private void OnDragCanceled(InputAction.CallbackContext context)
        {
            ReleaseObject();
        }

        private void TrySelectObject()
        {
            if (Mouse.current == null) return;

            Vector2 mousePosition = Mouse.current.position.ReadValue();
            Vector2 worldPoint = _camera.ScreenToWorldPoint(mousePosition);

            // 2D raycast — origin is a point, direction is zero (point cast)
            RaycastHit2D hit = Physics2D.Raycast(worldPoint, Vector2.zero, maxRaycastDistance, draggableLayers);

            if (hit.collider != null)
            {
                Rigidbody2D rb = hit.collider.attachedRigidbody;

                if (rb != null && rb.bodyType == RigidbodyType2D.Dynamic)
                {
                    _selectedRigidbody = rb;
                    _selectedObject = rb.gameObject;
                    _grabOffset = (Vector2)_selectedObject.transform.position - worldPoint;
                    _isDragging = true;

                   
                }
            }
        }

        private void ReleaseObject()
        {
            if (_selectedRigidbody != null)
            {
                // Zero velocity to prevent objects from flying off
                _selectedRigidbody.linearVelocity = Vector2.zero;

            }

            
            _selectedRigidbody = null;
            _selectedObject = null;
            _isDragging = false;
        }

        private void FixedUpdate()
        {
            if (!_isDragging || _selectedRigidbody == null || Mouse.current == null)
                return;

            Vector2 mousePosition = Mouse.current.position.ReadValue();
            Vector2 worldPoint = _camera.ScreenToWorldPoint(mousePosition);
            Vector2 targetPoint = worldPoint + _grabOffset;

            // Direction and distance to target
            Vector2 direction = targetPoint - _selectedRigidbody.position;
            float distance = direction.magnitude;

            // Clamp max distance
            if (distance > maxDragDistance)
            {
                direction = direction.normalized * maxDragDistance;
                targetPoint = _selectedRigidbody.position + direction;
                direction = targetPoint - _selectedRigidbody.position;
                distance = maxDragDistance;
            }

            // Spring force toward target
            Vector2 force = direction.normalized * (dragForce * Mathf.Clamp01(distance / maxDragDistance));

            // Damping force — counteract current velocity
            Vector2 currentVelocity = _selectedRigidbody.linearVelocity; 

            Vector2 dampingForce = -currentVelocity * dragDamping;

            _selectedRigidbody.AddForce(force + dampingForce, ForceMode2D.Force);
        }

    }
}
