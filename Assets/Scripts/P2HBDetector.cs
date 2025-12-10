using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class P2HBDetector : MonoBehaviour
{
    public PlayerTwoStats playerStats;
    public PlayerTwoManager manager;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerOneManager enemy = collision.GetComponent<PlayerOneManager>();
        if(enemy != null)
        {
            if (manager.P2AttackType == 1)
            {
                float damage = playerStats.lightDmg;
                enemy.TakeDamage(damage, manager.latCtr, manager.P2AttackType);
                manager.latCtr += 1;
                manager.lightAttackSound.Play();
            }
            else if(manager.P2AttackType == 2)
            {
                float damage = playerStats.heavyDmg;
                enemy.TakeDamage(damage, manager.latCtr, manager.P2AttackType);
                manager.latCtr += 2;
                manager.heavyAttackSound.Play();
            }
            manager.StartReset();
        }
    }
}
