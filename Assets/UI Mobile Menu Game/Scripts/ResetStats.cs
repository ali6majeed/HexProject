using UnityEngine;

public class ResetStats : StateMachineBehaviour
{
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        ResetIfExists(animator, "open");
        ResetIfExists(animator, "close");
    }

    private static void ResetIfExists(Animator animator, string parameterName)
    {
        if (animator == null || string.IsNullOrEmpty(parameterName))
            return;

        for (int i = 0; i < animator.parameterCount; i++)
        {
            AnimatorControllerParameter p = animator.parameters[i];
            if (p != null && p.name == parameterName && p.type == AnimatorControllerParameterType.Trigger)
            {
                animator.ResetTrigger(parameterName);
                return;
            }
        }
    }
}
