using UnityEngine;
using UnityEngine.InputSystem;

public class MenuManager : MenuInterface
{
    private ActiveManager active;

    public MenuButton selected;

    private static bool upPressed = false;
    private static bool downPressed = false;
    private static bool enterPressed = false;

    void Start()
    {
        active = GameObject.FindWithTag("GameController").GetComponent<ActiveManager>();

        if (!active.menu.IsActiveMenu(this))
            gameObject.SetActive(false);

        selected.Select();
    }

    void Update()
    {
        if (!active.menu.IsActiveMenu(this)) return;

        // Move menu up
        if (Keyboard.current.wKey.isPressed ||
            Keyboard.current.upArrowKey.isPressed)
        {
            if (!upPressed)
                selected = selected.ButtonUp();

            upPressed = true;
        }
        else
        {
            upPressed = false;
        }

        // Move menu down
        if (Keyboard.current.sKey.isPressed ||
            Keyboard.current.downArrowKey.isPressed)
        {
            if (!downPressed)
                selected = selected.ButtonDown();

            downPressed = true;
        }
        else
        {
            downPressed = false;
        }

        // Check for enter button
        if (Keyboard.current.enterKey.isPressed)
        {
            if (!enterPressed)
                selected.ButtonPressed();

            enterPressed = true;
        }
        else
        {
            enterPressed = false;
        }
    }

    // Triggered when the player wants to select menu
    override public void MenuTrigger()
    {
        ActiveMenu menu = GameObject.FindWithTag("GameController").GetComponent<ActiveMenu>();

        menu.CloseMenu();
        menu.SetMenu(this);
    }
}
