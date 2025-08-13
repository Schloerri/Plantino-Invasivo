using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;


public class CameraController : MonoBehaviour
{
    public float moveSpeed = 5f;

    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();

        if (cam == null)
        {
            Debug.LogError("Camera component not found!");
            return;
        }

        Debug.Log("Camera Controller started");
    }

    void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        Vector3 move = new Vector3(moveX, moveY, 0f).normalized;
        Vector3 newPos = cam.transform.position + move * moveSpeed * Time.deltaTime;

        // Z bleibt konstant, typischerweise -10 für 2D
        newPos.z = -70f;

        cam.transform.position = newPos;
    }
}

