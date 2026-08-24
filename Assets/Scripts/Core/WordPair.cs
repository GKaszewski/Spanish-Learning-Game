using System;

[Serializable]
public class WordPair : IEquatable<WordPair>
{
    public string Source;
    public string Target;

    public WordPair() { }

    public WordPair(string source, string target)
    {
        Source = source;
        Target = target;
    }

    public bool Equals(WordPair other)
    {
        if (other is null) return false;
        return Source == other.Source && Target == other.Target;
    }

    public override bool Equals(object obj) => Equals(obj as WordPair);

    public override int GetHashCode()
    {
        unchecked
        {
            int hash = 17;
            hash = hash * 31 + (Source?.GetHashCode() ?? 0);
            hash = hash * 31 + (Target?.GetHashCode() ?? 0);
            return hash;
        }
    }
}
