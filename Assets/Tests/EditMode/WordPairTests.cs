using NUnit.Framework;

public class WordPairTests
{
    [Test]
    public void Constructor_SetsSourceAndTarget()
    {
        var pair = new WordPair("hola", "hello");
        Assert.AreEqual("hola", pair.Source);
        Assert.AreEqual("hello", pair.Target);
    }

    [Test]
    public void DefaultConstructor_CreatesEmptyPair()
    {
        var pair = new WordPair();
        Assert.IsNull(pair.Source);
        Assert.IsNull(pair.Target);
    }

    [Test]
    public void Equals_SameValues_ReturnsTrue()
    {
        var a = new WordPair("hola", "hello");
        var b = new WordPair("hola", "hello");
        Assert.AreEqual(a, b);
    }

    [Test]
    public void Equals_DifferentValues_ReturnsFalse()
    {
        var a = new WordPair("hola", "hello");
        var b = new WordPair("gato", "cat");
        Assert.AreNotEqual(a, b);
    }
}
