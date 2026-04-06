using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    public GameObject player;

    public float rotationSpeed = 0.2f;
    public float minYAngle = 10f;
    public float maxYAngle = 50f;

    private float currentX = 0f;
    private float currentY = 0f;
    private float distance;

    void Start()
    {
        distance = Vector3.Distance(transform.position, player.transform.position);
    }

    void LateUpdate()
    {
        if (player == null)
        {
            return;
        }

        if (Mouse.current != null)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();

            currentX += mouseDelta.x * rotationSpeed;
            currentY -= mouseDelta.y * rotationSpeed;

            currentY = Mathf.Clamp(currentY, minYAngle, maxYAngle);
        }

        Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);

        transform.position = player.transform.position + rotation * new Vector3(0, 0, -distance);
        transform.LookAt(player.transform.position);
    }
}