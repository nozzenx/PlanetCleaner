using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    public static PlayerAnimator Instance;

    [SerializeField] private Animator animator;

    [SerializeField] private float blendTime = 0.1f;

    private int _cleaningFrame;

    private void Awake()
    {
        Instance = this;
    }

    public void SetMove(float input, bool isSprinting)
    {
        float target = 0f;

        if (input > 0.1f) target = isSprinting ? 1f : 0.5f;

        animator.SetFloat("Speed", target, blendTime, Time.deltaTime);
    }

    public void ReportCleaning()
    {
        _cleaningFrame = Time.frameCount;
    }

    private void LateUpdate()
    {
        animator.SetBool("IsCleaning", _cleaningFrame == Time.frameCount);
    }
}
