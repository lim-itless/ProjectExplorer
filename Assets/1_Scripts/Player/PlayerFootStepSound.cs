using UnityEngine;

public class PlayerFootstepSound : MonoBehaviour
{
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private PlayerGroundChecker _groundChecker;
    [SerializeField] private AudioClip _footstepClip;

    [SerializeField] private float _walkInterval = 0.5f;
    [SerializeField] private float _runInterval = 0.3f;

    private float _timer;

    private void Update()
    {
        PlayFootstepSound();
    }

    private void PlayFootstepSound()
    {
        Vector2 moveInput = InputManager.Instance.MoveInput;

        if (moveInput.sqrMagnitude <= 0.01f)
        {
            _timer = 0f;
            _audioSource.Stop();
            return;
        }

        if (_groundChecker.IsGrounded == false)
        {
            _timer = 0f;
            _audioSource.Stop();
            return;
        }

        _timer += Time.deltaTime;

        float interval = InputManager.Instance.IsRunPressed ? _runInterval : _walkInterval;

        if (_timer < interval)
        {
            return;
        }

        _timer = 0f;
        _audioSource.PlayOneShot(_footstepClip);
    }
}