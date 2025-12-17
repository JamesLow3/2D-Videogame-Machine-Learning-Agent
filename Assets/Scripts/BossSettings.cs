// Determines the type of Boss that would be used
using UnityEngine;

public static class BossSettings
{
    public static BossDifficulty bossDifficulty = BossDifficulty.Easy;

    public enum BossDifficulty
    {
        Easy,
        Hard
    }
}
