using System;
using System.Collections.Generic;

public interface IWordProvider
{
    void LoadWords(Action<List<WordPair>> onComplete);
}
