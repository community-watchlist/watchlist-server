using Domain.Languages;

namespace Tests.Data.Languages;

public static class LanguagesTestData
{
    public static Language EnglishLanguage( ) => Language.New(
        LanguageCode.English,
        name: "English");
    
    public static Language SpanishLanguage() => Language.New(
        LanguageCode.Spanish,
        name: "Español");

    public static Language JapaneseLanguage() => Language.New(
        LanguageCode.Japanese,
        name: "日本語");

    public static Language UkrainianLanguage() => Language.New(
        LanguageCode.Ukrainian,
        name: "Українська");
}