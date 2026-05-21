using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

public static class SceneAddressablesLoader
{
    
    private static AsyncOperationHandle<SceneInstance> loadHandle;
    
    private static int lastLevelIndex = -1;

    
    public static void LoadLevelSceneAsync(int levelIndex)
    {
        lastLevelIndex = levelIndex;
        loadHandle = Addressables.LoadSceneAsync($"Level {levelIndex}", LoadSceneMode.Single);
    }
    
    public static void LoadNextLevelSceneAsync(int maxSceneLevel)
    {
        if (lastLevelIndex == -1 || lastLevelIndex >= maxSceneLevel)
        {
            LoadMainScene();
            return;
        }
        
        loadHandle = Addressables.LoadSceneAsync($"Level {++lastLevelIndex}", LoadSceneMode.Single);
    }
    
    public static void LoadPreviousLevelSceneAsync()
    {
        if (lastLevelIndex <= 1) 
        {
            LoadMainScene();
            return;
        }
        
        loadHandle = Addressables.LoadSceneAsync($"Level {--lastLevelIndex}", LoadSceneMode.Single);
    }
    
    public static void ReloadLevelSceneAsync()
    {
        if (lastLevelIndex == -1) 
        {
            LoadMainScene();
            return;
        }
        
        loadHandle = Addressables.LoadSceneAsync($"Level {lastLevelIndex}", LoadSceneMode.Single);
    }

    private static void LoadMainScene()
    {
        SceneManager.LoadScene(0, LoadSceneMode.Single);
    }
    
    private static void UnloadLevelSceneAsync()
    {
        Addressables.UnloadSceneAsync(loadHandle);
    }
}

