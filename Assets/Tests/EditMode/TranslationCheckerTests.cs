using NUnit.Framework;

public class TranslationCheckerTests
{
    [Test]
    public void Check_CorrectTranslation_SourceToTarget_ReturnsTrue()
    {
        var word = new WordPair("hola", "hello");
        Assert.IsTrue(TranslationChecker.Check("hello", word, TranslationDirection.SourceToTarget));
    }

    [Test]
    public void Check_CorrectTranslation_TargetToSource_ReturnsTrue()
    {
        var word = new WordPair("hola", "hello");
        Assert.IsTrue(TranslationChecker.Check("hola", word, TranslationDirection.TargetToSource));
    }

    [Test]
    public void Check_WrongTranslation_ReturnsFalse()
    {
        var word = new WordPair("hola", "hello");
        Assert.IsFalse(TranslationChecker.Check("goodbye", word, TranslationDirection.SourceToTarget));
    }

    [Test]
    public void Check_CaseInsensitive()
    {
        var word = new WordPair("hola", "Hello");
        Assert.IsTrue(TranslationChecker.Check("HELLO", word, TranslationDirection.SourceToTarget));
        Assert.IsTrue(TranslationChecker.Check("hello", word, TranslationDirection.SourceToTarget));
    }

    [Test]
    public void Check_EmptyInput_ReturnsFalse()
    {
        var word = new WordPair("hola", "hello");
        Assert.IsFalse(TranslationChecker.Check("", word, TranslationDirection.SourceToTarget));
    }

    [Test]
    public void GetDisplayWord_SourceToTarget_ReturnsSource()
    {
        var word = new WordPair("hola", "hello");
        Assert.AreEqual("hola", TranslationChecker.GetDisplayWord(word, TranslationDirection.SourceToTarget));
    }

    [Test]
    public void GetDisplayWord_TargetToSource_ReturnsTarget()
    {
        var word = new WordPair("hola", "hello");
        Assert.AreEqual("hello", TranslationChecker.GetDisplayWord(word, TranslationDirection.TargetToSource));
    }

    [Test]
    public void GetHint_ReturnsSubstring()
    {
        var word = new WordPair("hola", "hello");
        var hint = TranslationChecker.GetHint(word, TranslationDirection.SourceToTarget, 3);
        Assert.AreEqual("hel", hint);
    }
}
