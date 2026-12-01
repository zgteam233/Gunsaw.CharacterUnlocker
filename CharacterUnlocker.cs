using BepInEx.Logging;
using UnityEngine;
namespace Gunsaw.CharacterUnlocker;

public sealed class CharacterUnlocker
{
    private readonly ManualLogSource _logger;

    private readonly int[] _originalValues = new int[14];

    private bool _backedUp;

    public CharacterUnlocker(ManualLogSource logger)
    {
        _logger = logger;
    }

    public void UnlockAll()
    {
        if (_backedUp)
            return;

        // 备份原来的解锁状态
        for (int i = 0; i < 14; i++)
        {
            string key = "charUnlocked" + i;

            _originalValues[i] = PlayerPrefs.GetInt(key, 0);
        }

        _backedUp = true;

        // 临时解锁全部角色
        for (int i = 0; i < 14; i++)
        {
            PlayerPrefs.SetInt("charUnlocked" + i, 1);
        }

        PlayerPrefs.Save();

        _logger.LogInfo("Temporarily unlocked all 12 characters.");
    }

    public void RestoreAll()
    {
        if (!_backedUp)
            return;

        // 恢复原来的解锁状态
        for (int i = 0; i < 14; i++)
        {
            PlayerPrefs.SetInt(
                "charUnlocked" + i,
                _originalValues[i]
            );
        }

        PlayerPrefs.Save();

        _backedUp = false;

        _logger.LogInfo("Original character unlock states restored.");
    }
}