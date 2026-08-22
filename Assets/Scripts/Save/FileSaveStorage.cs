using System.IO;
using UnityEngine;

public class FileSaveStorage : ISaveStorage
{
    private string GetPath(string key) =>
        Path.Combine(Application.persistentDataPath, $"{key}.sav");

    public void Write(string key, string data)
    {
        File.WriteAllText(GetPath(key), data);
    }

    public string Read(string key)
    {
        var path = GetPath(key);
        return File.Exists(path) ? File.ReadAllText(path) : null;
    }

    public bool Exists(string key) => File.Exists(GetPath(key));
}
