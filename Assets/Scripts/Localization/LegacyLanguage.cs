namespace LegacyRP.Localization {
 public enum LegacyLanguage { Arabic, Turkish, English }
 public static class LegacyLanguageCatalog {
  public static readonly LegacyLanguage[] Supported = { LegacyLanguage.Arabic, LegacyLanguage.Turkish, LegacyLanguage.English };
  public static bool IsSupported(LegacyLanguage language) {
   return language == LegacyLanguage.Arabic || language == LegacyLanguage.Turkish || language == LegacyLanguage.English;
  }
  public static bool IsRightToLeft(LegacyLanguage language) { return language == LegacyLanguage.Arabic; }
 }
}
