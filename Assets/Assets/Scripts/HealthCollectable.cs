using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthCollectable : MonoBehaviour
{
    public float healAmount = 1f;       
    public AudioSource collectSound; 

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Health playerHealth = collision.GetComponent<Health>();

            if (playerHealth != null)
            {
                playerHealth.AddHealth(healAmount);   
            }

            if (collectSound != null)
                collectSound.Play();

            Destroy(gameObject); 
        }
    }
}
