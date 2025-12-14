using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SAW : MonoBehaviour
{
    public float movementDistance;
    public float speed; 
    public float damage;
    private bool movingLeft;
    private float liftEdge;
    private float rightEdge;

    private void Awake()
    {
        liftEdge = transform.position.x - movementDistance;
        rightEdge = transform.position.x + movementDistance;
    }
    private void Update()
    {
        if (movingLeft)
        {
            if(transform.position.x > liftEdge)
            {
                transform.position = new Vector3(transform.position.x - speed * Time.deltaTime, transform.position.y , transform.position.z); 
            }
            else 
            movingLeft = false;
        }
        else
        {
            if(transform.position.x < rightEdge)
            {
                transform.position = new Vector3(transform.position.x + speed * Time.deltaTime, transform.position.y , transform.position.z); 

            }
            else 
            movingLeft = true;
        }
    }
    private void OnTriggerEnter2D (Collider2D collision)
    {
        if (collision.tag == "Player" ){
        collision.GetComponent<Health>().TakeDamage(damage);
        }
    }
}
