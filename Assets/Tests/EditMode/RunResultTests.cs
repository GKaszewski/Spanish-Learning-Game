using NUnit.Framework;

public class RunResultTests
{
    [Test]
    public void Constructor_SetsAllFields()
    {
        var result = new RunResult(
            difficulty: DifficultyLevel.Hard,
            score: 150,
            guessed: 20,
            skipped: 3,
            timestamp: "2026-08-22T12:00:00Z"
        );

        Assert.AreEqual(DifficultyLevel.Hard, result.Difficulty);
        Assert.AreEqual(150, result.Score);
        Assert.AreEqual(20, result.Guessed);
        Assert.AreEqual(3, result.Skipped);
        Assert.AreEqual("2026-08-22T12:00:00Z", result.Timestamp);
    }
}
