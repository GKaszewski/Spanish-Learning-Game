using System;
using Newtonsoft.Json;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    private const string SaveKey = "profile";
    private ISaveStorage storage;
    private SaveData data;

    [SerializeField] private ScoreState scoreState;
    [SerializeField] private GameSettings gameSettings;

    public SaveData Data => data;

    private void Awake()
    {
#if UNITY_WEBGL
        storage = new PlayerPrefSaveStorage();
#else
        storage = new FileSaveStorage();
#endif
        Load();
    }

    public void Load()
    {
        if (!storage.Exists(SaveKey))
        {
            data = new SaveData();
            ApplyToState();
            return;
        }

        var raw = storage.Read(SaveKey);

        try
        {
            var json = SaveEncryptor.Decrypt(raw);
            data = JsonConvert.DeserializeObject<SaveData>(json);
            data = SaveMigrator.Migrate(data);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Failed to load save, starting fresh: {e.Message}");
            data = new SaveData();
        }

        ApplyToState();
    }

    public void Save()
    {
        SyncFromState();
        var json = JsonConvert.SerializeObject(data, Formatting.None);
        var encrypted = SaveEncryptor.Encrypt(json);
        storage.Write(SaveKey, encrypted);
    }

    public void RecordFinishedRun(RunResult result)
    {
        data.TotalWordsGuessed += result.Guessed;
        data.TotalWordsSkipped += result.Skipped;
        data.RunHistory.Add(result);
        scoreState.TryUpdateHighScore(result.Difficulty, result.Score);
        data.HighScores = scoreState.GetAllHighScores();
        Save();
    }

    private void ApplyToState()
    {
        scoreState.LoadHighScores(data.HighScores);
        gameSettings.HintsEnabled = data.Settings.HintsEnabled;
        gameSettings.Direction = data.Settings.Direction;
    }

    private void SyncFromState()
    {
        data.HighScores = scoreState.GetAllHighScores();
        data.Settings.HintsEnabled = gameSettings.HintsEnabled;
        data.Settings.Direction = gameSettings.Direction;
    }
}
