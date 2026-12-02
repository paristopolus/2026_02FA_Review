using UnityEngine;

public class CombatController : MonoBehaviour
{
    public Animator animator;
    private int punchHash = Animator.StringToHash("Punch");

    private void OnPunch()
    {
        Debug.Log($"Punch!");
        animator.SetTrigger(punchHash);

    }
}
