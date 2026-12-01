using BepInEx;
using UnityEngine;
namespace Gunsaw.CharacterUnlocker;

[BepInPlugin(
    "com.github.zgteam233.gunsaw.characterunlocker",
    "Gunsaw Character Unlocker",
    "1.0.0"
)]
public class CharacterUnlockerPlugin : BaseUnityPlugin
{
    private CharacterUnlocker _unlocker;

    private void Awake()
    {
        Logger.LogInfo("Gunsaw Character Unlocker loaded!");

        _unlocker = new CharacterUnlocker(Logger);

        _unlocker.UnlockAll();
    }

    private void OnApplicationQuit()
    {
        _unlocker?.RestoreAll();
    }

    private void OnDestroy()
    {
        _unlocker?.RestoreAll();
    }
}