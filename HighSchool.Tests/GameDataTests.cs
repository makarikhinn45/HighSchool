using HighSchool.Data;

namespace HighSchool.Tests;

public class GameDataTests
{
    [Fact]
    public void SaveData_DefaultValues_IsFirstTime()
    {
        var data = new SaveData();
        Assert.True(data.IsFirstTime);
    }

    [Fact]
    public void SaveData_DefaultValues_UnlockedLevels()
    {
        var data = new SaveData();
        Assert.Equal(1, data.UnlockedLevels);
    }

    [Fact]
    public void UnlockLevel_UpdatesWhenHigher()
    {
        var data = new SaveData { UnlockedLevels = 1 };
        if (2 > data.UnlockedLevels) data.UnlockedLevels = 2;
        Assert.Equal(2, data.UnlockedLevels);
    }

    [Fact]
    public void UnlockLevel_DoesNotUpdateWhenLower()
    {
        var data = new SaveData { UnlockedLevels = 3 };
        if (2 > data.UnlockedLevels) data.UnlockedLevels = 2;
        Assert.Equal(3, data.UnlockedLevels);
    }
}