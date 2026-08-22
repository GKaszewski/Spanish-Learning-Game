using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

public class ApiWordProvider : MonoBehaviour, IWordProvider
{
    [SerializeField] private string apiUrl = "";

    public void LoadWords(Action<List<WordPair>> onComplete)
    {
        StartCoroutine(FetchWords(onComplete));
    }

    private IEnumerator FetchWords(Action<List<WordPair>> onComplete)
    {
        var words = new List<WordPair>();

        using (var request = UnityWebRequest.Get(apiUrl))
        {
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning($"API fetch failed: {request.error}");
                onComplete?.Invoke(words);
                yield break;
            }

            var raw = JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(
                request.downloadHandler.text);

            if (raw != null)
            {
                foreach (var entry in raw)
                {
                    if (entry.TryGetValue("source", out var source) &&
                        entry.TryGetValue("target", out var target))
                    {
                        words.Add(new WordPair(source, target));
                    }
                }
            }
        }

        onComplete?.Invoke(words);
    }
}
