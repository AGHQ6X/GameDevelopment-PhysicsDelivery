using UnityEngine;
using TMPro;

public class MenuButton : MonoBehaviour
{
    public TMP_Text text;

    public MenuButton buttonAbove;
    public MenuButton buttonBelow;

    public MenuInterface menuEntry;

    public void Select()
    {
        text.fontSize = 56;
    }

    private void Deselect()
    {
        text.fontSize = 48;
    }

    public MenuButton ButtonUp()
    {
        if (buttonAbove == null) return this;

        buttonAbove.Select();
        this.Deselect();

        return buttonAbove;
    }

    public MenuButton ButtonDown()
    {
        if (buttonBelow == null) return this;

        buttonBelow.Select();
        this.Deselect();

        return buttonBelow;
    }

    public void ButtonPressed()
    {
        if (menuEntry != null)
            menuEntry.MenuTrigger();
    }
}
