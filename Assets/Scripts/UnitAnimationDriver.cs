using UnityEngine;

public class UnitAnimationDriver : MonoBehaviour
{
    [Header("Assign the Animator on the Visual/Mesh child")]
    public Animator animator;

    [Header("Animator Params")]
    public string isMovingParam = "IsMoving";
    public string attackTrigger = "Attack";

    [Tooltip("How much movement counts as 'moving'")]
    public float moveEpsilon = 0.001f;

    private Vector3 lastPos;

    private void Awake()
    {
        lastPos = transform.position;
    }

    private void Update()
    {
        if (animator == null) return;

        Vector3 delta = transform.position - lastPos;
        bool isMoving = delta.sqrMagnitude > (moveEpsilon * moveEpsilon);

        animator.SetBool(isMovingParam, isMoving);
        lastPos = transform.position;
    }

    // يُستدعى فقط وقت الضربة (Damage)
    public void PlayAttack()
    {
        if (animator == null) return;
        animator.ResetTrigger(attackTrigger);
        animator.SetTrigger(attackTrigger);
    }
}