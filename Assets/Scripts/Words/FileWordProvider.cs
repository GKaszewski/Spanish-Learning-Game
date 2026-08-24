using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

public class FileWordProvider : IWordProvider
{
    private readonly string filePath;
    private readonly MonoBehaviour coroutineRunner;

    public FileWordProvider(string filePath, MonoBehaviour coroutineRunner = null)
    {
        this.filePath = filePath;
        this.coroutineRunner = coroutineRunner;
    }

    public void LoadWords(Action<List<WordPair>> onComplete)
    {
        if (filePath.StartsWith("http") || filePath.StartsWith("jar:") || Application.platform == RuntimePlatform.WebGLPlayer)
        {
            if (coroutineRunner != null)
                coroutineRunner.StartCoroutine(LoadWithWebRequest(onComplete));
            else
                Debug.LogError("FileWordProvider needs a coroutineRunner for WebGL/Android");
            return;
        }

        LoadFromDisk(onComplete);
    }

    private void LoadFromDisk(Action<List<WordPair>> onComplete)
    {
        var words = new List<WordPair>();

        if (!File.Exists(filePath))
        {
            Debug.LogWarning($"Word file not found: {filePath}");
            onComplete?.Invoke(words);
            return;
        }

        var content = File.ReadAllText(filePath);
        onComplete?.Invoke(ParseWords(content));
    }

    private IEnumerator LoadWithWebRequest(Action<List<WordPair>> onComplete)
    {
        using (var request = UnityWebRequest.Get(filePath))
        {
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning($"Failed to load words: {request.error}");
                onComplete?.Invoke(new List<WordPair>());
                yield break;
            }

            onComplete?.Invoke(ParseWords(request.downloadHandler.text));
        }
    }

    private List<WordPair> ParseWords(string json)
    {
        var words = new List<WordPair>();
        var raw = JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(json);

        if (raw == null) return words;

        foreach (var entry in raw)
        {
            if (entry.TryGetValue("source", out var source) &&
                entry.TryGetValue("target", out var target))
            {
                words.Add(new WordPair(source, target));
            }
        }

        return words;
    }
}
