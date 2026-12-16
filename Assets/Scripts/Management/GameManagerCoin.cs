using UnityEngine;

public class GameManagerCoin : GameManager
{
    public int targetCoins = 3;

    public Triggerable trigger;

    public override void AddCoins()
    {
        if (!isPlaying)
            return;

        currentCoins++;

        active.ui.UpdateCoins(currentCoins, targetCoins);

        if (currentCoins >= targetCoins && trigger != null)
        {
            trigger.Trigger();
        }
    }

    protected override void UpdateUI()
    {
        active.ui.UpdateDeliveries(currentScore, targetScore);
        active.ui.UpdateAttempts(currentAttempts);
        active.ui.UpdateCoins(currentCoins, targetCoins);
        active.ui.UpdateObjective(targetScore);
    }
}
