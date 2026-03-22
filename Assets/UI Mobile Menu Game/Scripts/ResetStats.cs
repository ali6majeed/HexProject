using UnityEngine;

public class ResetStats : StateMachineBehaviour
{
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        SafeResetTrigger(animator, "open");
        SafeResetTrigger(animator, "close");
    }

    private static void SafeResetTrigger(Animator animator, string parameterName)
    {
        if (animator == null || string.IsNullOrEmpty(parameterName))
            return;

        AnimatorControllerParameter[] parameters = animator.parameters;
        for (int i = 0; i < parameters.Length; i++)
        {
            AnimatorControllerParameter parameter = parameters[i];
            if (parameter != null && parameter.name == parameterName && parameter.type == AnimatorControllerParameterType.Trigger)
            {
                try
                {
                    animator.ResetTrigger(parameterName);
                }
                catch
                {
                    // Ignore missing/invalid trigger edge cases to avoid console spam.
                }
                return;
            }
        }
    }
}
