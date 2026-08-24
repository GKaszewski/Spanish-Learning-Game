public static class ChallengeResolver
{
    public static int GetPointsForCorrect(DifficultyProfile profile, bool hintsEnabled)
    {
        return hintsEnabled ? profile.PointsOnCorrectWithHints : profile.PointsOnCorrect;
    }

    public static int GetPointsForSkip(DifficultyProfile profile, bool hintsEnabled)
    {
        return hintsEnabled ? profile.PointsOnSkipWithHints : profile.PointsOnSkip;
    }
}
