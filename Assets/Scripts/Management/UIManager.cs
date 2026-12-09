using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TMP_Text deliveriesText;
    public TMP_Text attemptsText;
    public TMP_Text statusText;
    public TMP_Text coinsText;
    public TMP_Text pauseText;

    public void UpdateDeliveries(int current, int target)
    {
        deliveriesText.text =
            "Deliveries: " +
            current +
            " / " +
            target;
    }
    
    public void UpdateAttempts(int current)
    {
        attemptsText.text =
            "Attempts: " +
            current;
    }

    public void UpdateCoins(int current)
    {
        if (current < 0)
            coinsText.text = "";
        else
            coinsText.text =
                "Coins: " +
                current;
    }

    public void UpdateStatus(string status)
    {
        statusText.text = status;
    }

    public void PauseToggle(bool paused)
    {
        if (paused)
            pauseText.text = "||";
        else
            pauseText.text = "";
    }
}
