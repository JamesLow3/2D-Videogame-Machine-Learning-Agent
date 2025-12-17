using UnityEngine;
using UnityEngine.SceneManagement;

public class BossDifficultySelector : MonoBehaviour
{

    public void OnSelectDifficulty(string selectedDifficulty)
    {
        if (selectedDifficulty == "Easy")
        {
            BossSettings.bossDifficulty = BossSettings.BossDifficulty.Easy;
        }
        else {
            BossSettings.bossDifficulty = BossSettings.BossDifficulty.Hard;
        }
        
        SceneManager.LoadScene("BackgroundAndXP");
    }
}