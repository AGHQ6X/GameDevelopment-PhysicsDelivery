using UnityEngine;

public class Rotating : MonoBehaviour
{
    public Vector3 rotationSpeed = new Vector3(0f, 90f, 0f);

    private ActiveManager manager;

    void Start()
    {
        manager = GameObject.FindWithTag("GameController").GetComponent<ActiveManager>();
    }

    void Update()
    {
        if (!manager.paused)
        {
            Vector3 rotationThisFrame =
                rotationSpeed * Time.deltaTime;

            transform.Rotate(
                rotationThisFrame
            );
        }
    }
}
