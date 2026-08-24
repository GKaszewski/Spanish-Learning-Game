using NUnit.Framework;

public class SaveEncryptorTests
{
    [Test]
    public void EncryptDecrypt_RoundTrip_ReturnsOriginal()
    {
        var original = "{\"Version\":1,\"HighScores\":{}}";
        var encrypted = SaveEncryptor.Encrypt(original);
        var decrypted = SaveEncryptor.Decrypt(encrypted);
        Assert.AreEqual(original, decrypted);
    }

    [Test]
    public void Encrypt_ProducesDifferentOutput()
    {
        var original = "hello world";
        var encrypted = SaveEncryptor.Encrypt(original);
        Assert.AreNotEqual(original, encrypted);
    }

    [Test]
    public void EncryptDecrypt_EmptyString_Works()
    {
        var encrypted = SaveEncryptor.Encrypt("");
        var decrypted = SaveEncryptor.Decrypt(encrypted);
        Assert.AreEqual("", decrypted);
    }

    [Test]
    public void EncryptDecrypt_Unicode_Works()
    {
        var original = "{\"word\":\"niño\",\"emoji\":\"🎮\"}";
        var encrypted = SaveEncryptor.Encrypt(original);
        var decrypted = SaveEncryptor.Decrypt(encrypted);
        Assert.AreEqual(original, decrypted);
    }
}
