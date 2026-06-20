using UnityEngine;

public class PlayerFootstepSound : MonoBehaviour
{
    [SerializeField] private AudioSource AudioSource_Player;
    [SerializeField] private PlayerGroundChecker GroundChecker;
    [SerializeField] private AudioClip FootstepClip;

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
            AudioSource_Player.Stop();
            return;
        }

        if (GroundChecker.IsGrounded == false)
        {
            _timer = 0f;
            AudioSource_Player.Stop();
            return;
        }

        _timer += Time.deltaTime;

        float interval = InputManager.Instance.IsRunPressed ? _runInterval : _walkInterval;

        if (_timer < interval)
        {
            return;
        }

        _timer = 0f;
        AudioSource_Player.PlayOneShot(FootstepClip);
    }
}