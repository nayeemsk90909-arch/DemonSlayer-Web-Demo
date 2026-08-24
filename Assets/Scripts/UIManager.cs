using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public Text levelText;
    public Text timerText;
    public Slider playerHp;
    public Slider bossHp;
    void Awake() { Instance = this; }

    public void UpdateLevelUI(int level, float timer)
    {
        if (levelText) levelText.text = "Level " + level;
        UpdateTimer(timer);
    }

    public void UpdateTimer(float time)
    {
        if (timerText) timerText.text = string.Format("{0:00}:{1:00}", Mathf.FloorToInt(time/60), Mathf.FloorToInt(time%60));
    }

    public void ShowFail() { /* show fail modal */ }
}
