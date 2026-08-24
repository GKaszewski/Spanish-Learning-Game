using UnityEngine;

public class PlayerPrefSaveStorage : ISaveStorage
{
    public void Write(string key, string data)
    {
        PlayerPrefs.SetString(key, data);
        PlayerPrefs.Save();
    }

    public string Read(string key)
    {
        return PlayerPrefs.HasKey(key) ? PlayerPrefs.GetString(key) : null;
    }

    public bool Exists(string key) => PlayerPrefs.HasKey(key);
}
