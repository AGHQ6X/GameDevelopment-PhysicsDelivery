using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TMP_Text deliveriesText;
    public TMP_Text attemptsText;
    public TMP_Text objectiveText;
    public TMP_Text coinsText;
    public TMP_Text pauseText;

    public GameObject ui;

    public void ShowUI()
    {
        ui.SetActive(true);
    }

    public void UpdateDeliveries(int current, int target)
    {
        deliveriesText.text = "Deliveries: " + current + " / " + target;
    }
    
    public void UpdateAttempts(int current)
    {
        attemptsText.text = "Attempts: " + current;
    }

    public void UpdateCoins(int current, int target)
    {
        if (current < 0)
            coinsText.text = "";
        else
            coinsText.text = "Coins: " + current + " / " + target;
    }

    public void UpdateObjective(int target)
    {
        objectiveText.text = "Deliver " + target + " objects.\n" +
                             "Avoid the hazards.";
    }

    public void PauseToggle(bool paused)
    {
        if (paused)
            pauseText.text = "||";
        else
            pauseText.text = "";
    }
}
