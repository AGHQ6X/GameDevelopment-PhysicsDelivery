using UnityEngine;

public class GameManager : MonoBehaviour
{
    public int targetScore = 3;
    public int startingAttempts = 3;

    protected int currentScore = 0;
    protected int currentAttempts;
    protected int currentCoins = 0;

    public bool isPlaying;

    public Transform resetObjectPosition;
    public Transform resetPointPosition;
    public Transform resetCameraPosition;

    public ActiveManager active;
    public GameManager next;

    void Start()
    {
        currentAttempts = startingAttempts;

        if (isPlaying) Activate();
    }

    public void Activate()
    {
        isPlaying = true;

        active = GameObject.FindWithTag("GameController").GetComponent<ActiveManager>();
        active.active = this;

        GameObject.FindWithTag("ResetObject").transform.position = resetObjectPosition.position;
        GameObject.FindWithTag("ResetPoint").transform.position = resetPointPosition.position;

        GameObject.FindWithTag("Player").GetComponent<PlayerController>().ResetPlayer();
        GameObject.FindWithTag("DeliveryObject").GetComponent<DeliveryObject>().ResetDelivery();

        GameObject camera = GameObject.FindWithTag("MainCamera");
        camera.transform.position = resetCameraPosition.position;
        camera.transform.rotation = resetCameraPosition.rotation;

        UpdateUI();
    }

    public void AddScore()
    {
        if (!isPlaying)
            return;

        currentScore++;

        UpdateUI();

        if (currentScore >= targetScore)
        {
            WinGame();
        }
    }

    public virtual void AddCoins()
    {
        if (!isPlaying)
            return;

        currentCoins++;

        UpdateUI();
    }

    public void LoseAttempt()
    {
        if (!isPlaying)
            return;

        currentAttempts--;

        UpdateUI();

        if (currentAttempts <= 0)
        {
            LoseGame();
        }
    }

    protected virtual void UpdateUI()
    {
        active.ui.UpdateDeliveries(currentScore, targetScore);
        active.ui.UpdateAttempts(currentAttempts);
        active.ui.UpdateCoins(-1);
        active.ui.UpdateStatus("");
    }

    void WinGame()
    {
        isPlaying = false;

        // No next level
        if (next == null)
        {
            active.ui.UpdateStatus("YOU WIN!");

            ActiveManager am = GameObject.FindWithTag("GameController").GetComponent<ActiveManager>();
            am.active = null;
            am.paused = true;
        }
        // Move to next level
        else
        {
            next.Activate();
        }
    }

    void LoseGame()
    {
        isPlaying = false;

        active.ui.UpdateStatus("GAME OVER");

        ActiveManager am = GameObject.FindWithTag("GameController").GetComponent<ActiveManager>();
        am.active = null;
        am.paused = true;
    }
}
