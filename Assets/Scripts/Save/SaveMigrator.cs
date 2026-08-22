public static class SaveMigrator
{
    public static SaveData Migrate(SaveData data)
    {
        if (data == null)
            return new SaveData { Version = SaveData.CurrentVersion };

        data.Version = SaveData.CurrentVersion;
        return data;
    }
}
