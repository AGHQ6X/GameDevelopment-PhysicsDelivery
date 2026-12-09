using UnityEngine;

public class DeliveryObject : MonoBehaviour
{
    private Rigidbody rb;
    private ActiveManager manager;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        manager = GameObject.FindWithTag("GameController").GetComponent<ActiveManager>();
    }

    void Update()
    {
        if (manager.paused)
            rb.isKinematic = true;
        else
            rb.isKinematic = false;
    }

    public void ResetDelivery()
    {
        Transform resetPoint = GameObject.FindWithTag("ResetObject").GetComponent<Transform>();

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.position = resetPoint.position;
        rb.rotation = resetPoint.rotation;
    }
}