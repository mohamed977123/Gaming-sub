using UnityEngine;


    public class PlayerRespawn : MonoBehaviour
{
    private Transform currentCheckpoint;
    private Health playerHealth;
    private CameraController cam;

    private void Awake()
    {
        playerHealth = GetComponent<Health>();

        if (Camera.main != null)
            cam = Camera.main.GetComponent<CameraController>();
    }

    private void Update()
    {
        CheckFall();
    }

    private void CheckFall()
    {
        if (transform.position.y < -10f)  
        {
            if (playerHealth != null && !playerHealth.IsDead)
                playerHealth.TakeDamage(playerHealth.currentHealth);
        }
    }

    public void Respawn()
    {
        playerHealth.Respawn();

        if (currentCheckpoint != null)
            transform.position = currentCheckpoint.position;

        if (cam != null)
            cam.SnapToTarget();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Checkpoint"))
        {
            currentCheckpoint = collision.transform;
            collision.GetComponent<Collider2D>().enabled = false;
        }
    }
}