using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class facingChanger : MonoBehaviour
{
    public PlayerTwoStats playerStats;
    public PlayerTwoManager manager;
    public bool facingR = false;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerOneManager enemy = collision.GetComponent<PlayerOneManager>();
        if(enemy != null)
        {
            facingR = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        PlayerOneManager enemy = collision.GetComponent<PlayerOneManager>();
        if(enemy = null)
        {
            facingR = false;
        }
    }
}
