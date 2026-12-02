using UnityEngine;
using TMPro;

public class ActiveManager : MonoBehaviour
{
    public GameManager active;
    public bool paused = false;

    void Start()
    {
        if (active != null) active.Activate();
    }
}
