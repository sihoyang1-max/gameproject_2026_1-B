using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 30;

    private int currenthealth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currenthealth = maxHealth;
    }

    public void TakeDamge(int damage)
    {
        currenthealth -= damage;
        Debug.Log(name + "남은 체력 : " + currenthealth);

        if (currenthealth <= 0)
        {
            Destroy(gameObject);
        }
    }
}
