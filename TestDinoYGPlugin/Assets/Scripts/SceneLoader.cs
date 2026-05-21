using UnityEngine.SceneManagement;
using UnityEngine;

public class SceneLoader : MonoBehaviour
{
    public int maxSceneLevel = 12;
    public void LoadLevelScene(int index)
    {
        if (index >= 0 && index < SceneManager.sceneCountInBuildSettings) 
            SceneManager.LoadScene(index, LoadSceneMode.Single);
        else
        {
            SceneAddressablesLoader.LoadLevelSceneAsync(index);
        }
    }

    public void LoadNextScene()
    {
        SceneAddressablesLoader.LoadNextLevelSceneAsync(maxSceneLevel);
        /*int sceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (SceneManager.sceneCountInBuildSettings >= sceneIndex)
            SceneManager.LoadScene(sceneIndex, LoadSceneMode.Single);*/
    }

    public void LoadPreviousScene()
    {
        SceneAddressablesLoader.LoadPreviousLevelSceneAsync();
        /*int sceneIndex = SceneManager.GetActiveScene().buildIndex - 1;
        if (sceneIndex > 0)
            SceneManager.LoadScene(sceneIndex, LoadSceneMode.Single);*/
    }

    public void ReloadScene()
    {
        SceneAddressablesLoader.ReloadLevelSceneAsync();
        /*int sceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(sceneIndex, LoadSceneMode.Single);*/
    }
}
