using UnityEngine;
using UnityEngine.InputSystem;

public class ActiveManager : MonoBehaviour
{
    public GameManager active;
    public UIManager ui;
    public MenuManager menu;

    public bool paused = false;

    private bool pausePressed = false;

    void Start()
    {
        if (ui == null)
            ui = GetComponent<UIManager>();

        if (active != null) active.Activate();
    }

    void Update()
    {
        if (Keyboard.current.escapeKey.isPressed)
        {
            // Toggle pause if active
            if (!pausePressed && active != null)
                PauseToggle();

            pausePressed = true;
        }
        else
        {
            pausePressed = false;
        }
    }

    private void PauseToggle()
    {
        paused = !paused;

        ui.PauseToggle(paused);
    }
}
