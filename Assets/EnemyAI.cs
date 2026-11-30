using UnityEngine;
using System.Collections;
public class EnemyAI : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private float detectRange = 6.0f;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float windUpTime = 0;
    [SerializeField] private float attackRecovery = 0.4f;
    [SerializeField] private float attackCooldown = 1.0f;
    private bool isAttacking;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (playerHealth == null) return;

        Vector3 offest = OffestToPlayer();
        float distance = offest.magnitude;

        if (distance > detectRange || distance <= attackRange + 0.01f) return;
        transform.rotation = Quaternion.LookRotation(offest);
        Vector3 stopPoint = transform.position + offest.normalized * (distance - attackRange);
        transform.position = Vector3.MoveTowards(transform.position, stopPoint, moveSpeed * Time.deltaTime);
    }
    private Vector3 OffestToPlayer()
    {
        Vector3 offest = playerHealth.transform.position - transform.position;
        offest.y = 0;
        return offest;
    }
    private IEnumerator Attack()
    {
        isAttacking = true;

        Debug.Log("적 공격 준비", this);
        yield return new WaitForSeconds(windUpTime);

        if (playerHealth != null && !playerHealth.IsDead() && OffestToPlayer().magnitude

    }
}
