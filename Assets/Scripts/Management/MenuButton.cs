using UnityEngine;
using TMPro;

public class MenuButton : MonoBehaviour
{
    private TMP_Text text;

    public MenuButton buttonAbove;
    public MenuButton buttonBelow;

    void Start()
    {
        text = GetComponent<TMP_Text>();
    }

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
}
