using UnityEngine;

public class GameOverMenuScript : MonoBehaviour
{
    public void OnRetryButton()
    {
        GameManager.Retry();
    }
}
