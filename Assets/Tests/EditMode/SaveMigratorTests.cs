using NUnit.Framework;

public class SaveMigratorTests
{
    [Test]
    public void Migrate_CurrentVersion_NoChanges()
    {
        var data = new SaveData { Version = SaveData.CurrentVersion };
        var migrated = SaveMigrator.Migrate(data);
        Assert.AreEqual(SaveData.CurrentVersion, migrated.Version);
    }

    [Test]
    public void Migrate_NullData_ReturnsNewDefault()
    {
        var migrated = SaveMigrator.Migrate(null);
        Assert.IsNotNull(migrated);
        Assert.AreEqual(SaveData.CurrentVersion, migrated.Version);
    }

    [Test]
    public void Migrate_OldVersion_UpdatesToCurrentVersion()
    {
        var data = new SaveData { Version = 0 };
        var migrated = SaveMigrator.Migrate(data);
        Assert.AreEqual(SaveData.CurrentVersion, migrated.Version);
    }
}
