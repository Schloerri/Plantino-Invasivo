using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;

public class CreatureBehavior : NetworkBehaviour
{
    public float moveSpeed = 2f;
    private int moveDirection = 1;

    public LayerMask groundLayer;
    public Transform groundCheck;
    public float groundCheckDistance = 0.1f;

    void Start()
    {
        if (IsServer)
        {
            moveDirection = Random.value > 0.5f ? 1 : -1;
        }
    }

    void Update()
    {
        if (!IsServer) return; // Bewegung nur auf Server

        transform.Translate(Vector2.right * moveDirection * moveSpeed * Time.deltaTime);

        if (!IsGroundAhead())
        {
            moveDirection *= -1; // Richtung wechseln
        }
    }

    bool IsGroundAhead()
    {
        Vector2 checkPos = groundCheck.position + Vector3.right * moveDirection * 0.5f;
        RaycastHit2D hit = Physics2D.Raycast(checkPos, Vector2.down, groundCheckDistance, groundLayer);
        return hit.collider != null;
    }
}

