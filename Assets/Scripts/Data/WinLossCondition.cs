using System;

[Serializable]
public class WinCondition
{
    public WinConditionType Type = WinConditionType.SurviveAllWaves;
    public int Threshold;
}

[Serializable]
public class LossCondition
{
    public LossConditionType Type = LossConditionType.PlayerDead;
    public int Threshold;
}
