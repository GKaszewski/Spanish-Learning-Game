using NUnit.Framework;
using UnityEngine;

public class ChallengeResolverTests
{
    private DifficultyProfile CreateProfile(int pointsCorrect, int pointsCorrectHints, int pointsSkip, int pointsSkipHints)
    {
        var profile = ScriptableObject.CreateInstance<DifficultyProfile>();
        profile.PointsOnCorrect = pointsCorrect;
        profile.PointsOnCorrectWithHints = pointsCorrectHints;
        profile.PointsOnSkip = pointsSkip;
        profile.PointsOnSkipWithHints = pointsSkipHints;
        return profile;
    }

    [Test]
    public void GetPointsForCorrect_NoHints_ReturnsFullPoints()
    {
        var profile = CreateProfile(10, 5, -10, -5);
        Assert.AreEqual(10, ChallengeResolver.GetPointsForCorrect(profile, hintsEnabled: false));
    }

    [Test]
    public void GetPointsForCorrect_WithHints_ReturnsReducedPoints()
    {
        var profile = CreateProfile(10, 5, -10, -5);
        Assert.AreEqual(5, ChallengeResolver.GetPointsForCorrect(profile, hintsEnabled: true));
    }

    [Test]
    public void GetPointsForSkip_NoHints_ReturnsNegativePoints()
    {
        var profile = CreateProfile(10, 5, -10, -5);
        Assert.AreEqual(-10, ChallengeResolver.GetPointsForSkip(profile, hintsEnabled: false));
    }

    [Test]
    public void GetPointsForSkip_WithHints_ReturnsReducedPenalty()
    {
        var profile = CreateProfile(10, 5, -10, -5);
        Assert.AreEqual(-5, ChallengeResolver.GetPointsForSkip(profile, hintsEnabled: true));
    }
}
