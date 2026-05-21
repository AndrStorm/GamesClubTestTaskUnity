using System;

public static class LanguageHandler
{
    public static LanguageType language
    {
        get => _language;
        set
        {
            _language = value;
            OnLanguageChanged?.Invoke();
        }
    }
    private static LanguageType _language = LanguageType.Russian;
    
    
    public static event Action OnLanguageChanged;
}

public enum LanguageType
{
    Russian,
    English
}