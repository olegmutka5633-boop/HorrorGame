using UnityEngine;

public class Pause : MonoBehaviour
{
    private bool isPause = false;
    public void OnOffPause()
    {
        if (!isPause)
        {
            Time.timeScale = 0f;
            isPause = true;
            return; // якщо цього не було то перевірка 2 рази була б
        }
        Time.timeScale = 1f;
        isPause = false;
    }
}
