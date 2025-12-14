using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Follow Settings")]
    public float cameraSpeed = 5f;

    [Header("Clamp Settings")]
    public float minX, maxX;
    public float minY, maxY;

    private Vector3 velocity = Vector3.zero;

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 targetPos = new Vector3(
            target.position.x,
            target.position.y,
            -10f
        );

        Vector3 smoothPos = Vector3.SmoothDamp(
            transform.position,
            targetPos,
            ref velocity,
            1f / cameraSpeed
        );

        float clampX = Mathf.Clamp(smoothPos.x, minX, maxX);
        float clampY = Mathf.Clamp(smoothPos.y, minY, maxY);

        transform.position = new Vector3(clampX, clampY, -10f);
    }

   public void SnapToTarget()
{
    if (target == null) return;

    Vector2 newCamPosition = target.position;
    float ClampX = Mathf.Clamp(newCamPosition.x, minX, maxX);
    float ClampY = Mathf.Clamp(newCamPosition.y, minY, maxY);
    transform.position = new Vector3(ClampX, ClampY, -10f);
}
}

