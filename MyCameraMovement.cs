using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class CameraMovement : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 10f;
    [SerializeField] private float _rotationSpeed = 3.0f;

    [SerializeField] private float _minPitch = -80f;
    [SerializeField] private float _maxPitch = 80f;

    private Vector2 _rotation = Vector2.zero;
    private Vector3 _moveVector = Vector3.zero;

    private Rigidbody _rigidbody;

    [SerializeField] private InputActionAsset _inputActions;

    private InputAction _lookAction;
    private InputAction _moveAction;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _rigidbody.useGravity = false;
        Cursor.lockState = CursorLockMode.Locked;

        _lookAction = _inputActions.FindActionMap("Camera").FindAction("Look");
        _moveAction = _inputActions.FindActionMap("Camera").FindAction("Move");

        _lookAction.Enable();
        _moveAction.Enable();
    }

    private void Update()
    {
        Vector2 mouseDelta = _lookAction.ReadValue<Vector2>();
        _rotation += new Vector2(-mouseDelta.y, mouseDelta.x) * _rotationSpeed;

        _rotation.x = Mathf.Clamp(_rotation.x, _minPitch, _maxPitch);

        transform.eulerAngles = new Vector3(_rotation.x, _rotation.y, 0f);
        Vector2 moveInput = _moveAction.ReadValue<Vector2>();
        _moveVector = new Vector3(moveInput.x, 0f, moveInput.y) * _moveSpeed;
    }

    private void FixedUpdate()
    {
        _rigidbody.linearVelocity = transform.TransformDirection(_moveVector);
    }
}