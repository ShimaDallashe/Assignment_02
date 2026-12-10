using UnityEngine;

public static class UtilityFunctions {
    public static bool IsAnimationFinished(Animator animator, string stateName) {
        if (animator == null) return true;
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        if (stateInfo.IsName(stateName)) {// if now is playing specific animation
            if (stateInfo.normalizedTime >= 1f) {
                return true;
            }
        }
        return false;
    }
    
}

