using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private PlayerController playerController;
    private bool isAttacking;

    private Transform attackPoint;
    private int attackDamage = 10;
    private float attackRange = 1.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Mouse mouse = Mouse.current;

        if (mouse == null || isAttacking) return;
        if (playerController.IsNormalState() == false) return;

        if (mouse.leftButton.wasPressedThisFrame)
        {
            StartCoroutine(AttackAnimation);
        }
    }
    private IEnumerator AttackAnimation()
    {
        isAttacking = true;
        playerController.ChangeState(PlayerState.Attack);

        yield return new WaitForSeconds(0, 8f);

        animator.CrossFade("Blend Tree", 0.1f);
        playerController.ChangeState(PlayerState.Nornal);
        isAttacking = false;
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
