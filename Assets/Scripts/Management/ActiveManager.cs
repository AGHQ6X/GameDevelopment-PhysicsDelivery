using UnityEngine;
using UnityEngine.InputSystem;

public class ActiveManager : MenuInterface
{
    public GameManager active;
    private GameManager firstLevel;
    
    public UIManager ui;
    public MenuManager menu;

    public bool paused = true;

    private bool pausePressed = false;

    void Start()
    {
        if (ui == null)
            ui = GetComponent<UIManager>();

        firstLevel = active;

        if (active != null) active.Activate();

        paused = true;
    }

    void Update()
    {
        if (Keyboard.current.escapeKey.isPressed)
        {
            // Toggle pause if active and not in menu
            if (!pausePressed && active != null && menu == null)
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

    // Triggered when the player wants to start the first level
    override public void MenuTrigger()
    {
        if (active == null)
        {
            active = firstLevel;
            active.Activate();
        }

        paused = false;

        menu.gameObject.SetActive(false);
        menu = null;
    }
}
