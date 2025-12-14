using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpikeHeade : MonoBehaviour
{
    [Header("Patrol Settings")]
    public float patrolSpeed = 2f;
    public float damage = 1f;          
    public string playerTag = "Player";   

    private bool movingRight = true;

    private void Update()
    {
        Patrol();
    }

    private void Patrol()
    {
        Vector3 move = (movingRight ? Vector3.right : Vector3.left) * patrolSpeed * Time.deltaTime;
        transform.position += move;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Flip();
        }
        if (collision.CompareTag(playerTag))
        {
            Health playerHealth = collision.GetComponent<Health>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
        }
    }

    private void Flip()
    {
        movingRight = !movingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1f;
        transform.localScale = scale;
    }
    
}