using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bird : MonoBehaviour
{
    [SerializeField] private float force;
    [SerializeField] private float maxDistance;

    private Camera mainCamera;
    private Rigidbody2D rb;
    private Vector2 initialPosition, clampedPosition;

    // Start is called before the first frame update
    void Start()
    {
        mainCamera = Camera.main;
        rb = GetComponent<Rigidbody2D>();
        rb.isKinematic = true;
        initialPosition = transform.position;
    }

    // Update is called once per frame
    private void OnMouseDrag()
    {
        SetPosition();
    }

    private void SetPosition()
    {
        Vector2 dragPosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        clampedPosition = dragPosition;


        float dragDistance = Vector2.Distance(initialPosition, dragPosition);


        if (dragDistance > maxDistance)
        {
            clampedPosition = initialPosition + (dragPosition - initialPosition).normalized * maxDistance;
        }

        if (dragPosition.x > initialPosition.x)
        {
            clampedPosition.x = initialPosition.x;
        }

        transform.position = clampedPosition;
    }

    private void OnMouseUp()
    {
        Throw();
    }

    private void Throw()
    {
        rb.isKinematic = false;
        Vector2 throwVector = initialPosition - clampedPosition;
        rb.AddForce(throwVector * force);
        float resetTime = 5f;
        Invoke("Reset", resetTime);
    }

    private void Reset()
    {
        transform.position = initialPosition;
        rb.isKinematic = true;
        rb.velocity = Vector2.zero;
        mainCamera.GetComponent<CamaraMovement>().ResetPosition();
    }

}
