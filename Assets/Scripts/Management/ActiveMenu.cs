using UnityEngine;

public class ActiveMenu : MonoBehaviour
{
    private MenuManager menu;

    public MenuManager main;
    public MenuManager gameOver;
    public MenuManager youWin;

    public bool GetActive()
    {
        return menu != null;
    }

    public void MainMenu()
    {
        menu = main;
        menu.gameObject.SetActive(true);
    }

    public void GameOverMenu()
    {
        menu = gameOver;
        menu.gameObject.SetActive(true);
    }

    public void YouWinMenu()
    {
        menu = youWin;
        menu.gameObject.SetActive(true);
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
