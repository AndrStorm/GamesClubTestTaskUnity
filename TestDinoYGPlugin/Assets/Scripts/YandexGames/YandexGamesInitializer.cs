using UnityEngine;
using YG;

public class YandexGamesInitializer : MonoBehaviour
{
#if UNITY_WEBGL
    public static YandexGamesInitializer Instance { get; private set; }
    

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }
    
    private void Start()
    {
        SetUpYandexGamesLanguage();
    }

    private void SetUpYandexGamesLanguage()
    {
        if (YG2.envir.language == "ru")
        {
            LanguageHandler.language = LanguageType.Russian;
        }
        else
        {
            LanguageHandler.language = LanguageType.English;
        }
    }
    
    public bool CheckSDKAvailability()
    {
        return YG2.isSDKEnabled && YG2.platform == "YandexGames";
    }
    
#endif
}
