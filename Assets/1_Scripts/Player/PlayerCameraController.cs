using UnityEngine;

public class PlayerCameraController : MonoBehaviour
{
    [SerializeField] private Transform CameraRoot;
    [SerializeField] private Camera _mainCamera;

    [SerializeField] private float _mouseSensitivity = 0.1f;
    [SerializeField] private float _minPitch = -30f;
    [SerializeField] private float _maxPitch = 60f;

    [SerializeField] private float _minDistance = 2f;
    [SerializeField] private float _maxDistance = 8f;
    [SerializeField] private float _zoomSpeed = 5f;

    private float _currentDistance = 5f;
    private float _pitch;

    private void Update()
    {
        RotateYaw();
        RotatePitch();
        RefreshZoom();
    }

    private void RotateYaw()
    {
        Vector2 lookInput = InputManager.Instance.LookInput;
        transform.Rotate(Vector3.up * lookInput.x * _mouseSensitivity);
    }

    private void RotatePitch()
    {
        Vector2 lookInput = InputManager.Instance.LookInput;

        _pitch -= lookInput.y * _mouseSensitivity;
        _pitch = Mathf.Clamp(_pitch, _minPitch, _maxPitch);
        
        CameraRoot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
    }

    private void RefreshZoom()
    {
        float zoomInput = InputManager.Instance.ZoomInput;

        _currentDistance -= zoomInput * _zoomSpeed * Time.deltaTime;
        _currentDistance = Mathf.Clamp(_currentDistance, _minDistance, _maxDistance);

        Vector3 cameraPosition = _mainCamera.transform.localPosition;
        cameraPosition.z = -_currentDistance;

        _mainCamera.transform.localPosition = cameraPosition;
    }

}