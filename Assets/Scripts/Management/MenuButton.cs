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
        /* Exit game if there is no trigger object. This is both
         * helpful for debugging and makes it easy to create exit
         * buttons. The preprocessor directive allows the code to
         * stop the application in both editor mode and fully
         * compiled mode. */
        if (menuEntry == null)
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        // If there was a trigger, activate it
        menuEntry.MenuTrigger();
    }
}
