using System.Collections;
using BepInEx; 
using UnityEngine.SceneManagement;

namespace Gunsaw.CharacterUnlocker;

[BepInPlugin(
    "com.github.zgteam233.gunsaw.characterunlocker",
    "Gunsaw Character Unlocker",
    "1.0.0"
)]
public class CharacterUnlockerPlugin : BaseUnityPlugin
{
    private void Awake()
    {
        Logger.LogInfo("Gunsaw Character Unlocker loaded!");

        // 注册场景加载事件
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Logger.LogInfo($"Scene loaded: {scene.name}");

        // 等待一帧，让场景对象完成初始化
        StartCoroutine(DiscoverAfterSceneLoaded());
    }

    private IEnumerator DiscoverAfterSceneLoaded()
    {
        yield return null;

        CharacterUnlocker unlocker =
            new CharacterUnlocker(Logger);

        // 只读取角色索引，暂时不修改存档
        unlocker.DiscoverCharacterIndices();
    }

    private void OnDestroy()
    {
        // 解除事件订阅
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}