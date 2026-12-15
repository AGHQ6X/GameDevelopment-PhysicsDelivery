using UnityEngine;

public class ExitTrigger : MenuInterface
{
    // Triggered when the player wants to exit the game
    override public void MenuTrigger()
    {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }
}
