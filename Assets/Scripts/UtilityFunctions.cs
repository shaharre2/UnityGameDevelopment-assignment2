using UnityEngine;

public class UtilityFunctions : MonoBehaviour
{
    public static bool IsAnimationFinished(Animator animator, string animationName)
    {
        if (animator == null) return true;
        if (animator.IsInTransition(0)) return false;

        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        if (!stateInfo.IsName(animationName)) return false;

        return stateInfo.normalizedTime >= 1.0f;
    }
}
