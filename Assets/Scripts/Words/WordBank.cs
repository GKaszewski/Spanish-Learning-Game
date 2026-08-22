using System;
using System.Collections.Generic;
using UnityEngine;

public class WordBank : MonoBehaviour
{
    private List<WordPair> words = new List<WordPair>();
    private HashSet<int> usedIndices = new HashSet<int>();

    public bool IsLoaded => words.Count > 0;
    public int TotalWords => words.Count;
    public int RemainingWords => words.Count - usedIndices.Count;

    public event Action OnWordsLoaded;

    public void SetWords(List<WordPair> loadedWords)
    {
        words = new List<WordPair>(loadedWords);
        usedIndices.Clear();
        OnWordsLoaded?.Invoke();
    }

    public WordPair GetRandomUnusedWord()
    {
        if (words.Count == 0) return null;

        if (usedIndices.Count >= words.Count)
            usedIndices.Clear();

        int index;
        do
        {
            index = UnityEngine.Random.Range(0, words.Count);
        } while (usedIndices.Contains(index));

        usedIndices.Add(index);
        return words[index];
    }

    public void ResetUsedWords()
    {
        usedIndices.Clear();
    }
}
