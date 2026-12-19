using UnityEngine;

public class NormalTarget : TargetBase
{
    protected override void SetupStats()
    {
        ConfigureStats(1, 10, Color.green);
    }

    public override int GetScoreReward()
    {
        return BasePoints;
    }
}