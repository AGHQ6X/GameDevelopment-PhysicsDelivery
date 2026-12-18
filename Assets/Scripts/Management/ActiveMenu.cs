using UnityEngine;

public class ActiveMenu : MonoBehaviour
{
    private MenuManager menu;

    public MenuManager main;
    public MenuManager controlls;
    public MenuManager gameOver;
    public MenuManager youWin;

    void Start()
    {
        menu = main;
    }

    public bool GetActive()
    {
        return menu != null;
    }

    public void SetMenu(MenuManager newMenu)
    {
        menu = newMenu;
        menu.gameObject.SetActive(true);
    }

    public void MainMenu()
    {
        SetMenu(main);
    }

    public void ControllsMenu()
    {
        SetMenu(controlls);
    }

    public void GameOverMenu()
    {
        SetMenu(gameOver);
    }

    public void YouWinMenu()
    {
        SetMenu(youWin);
    }

    public void CloseMenu()
    {
        menu.gameObject.SetActive(false);
        menu = null;
    }

    public bool IsActiveMenu(MenuManager menuManager)
    {
        return menu == menuManager;
    }
}
