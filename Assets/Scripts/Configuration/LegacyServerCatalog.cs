namespace LegacyRP.Configuration {
 public enum LegacyServer { Arabic, Turkish, English }
 public static class LegacyServerCatalog {
  public static readonly LegacyServer[] AvailableServers = { LegacyServer.Arabic, LegacyServer.Turkish, LegacyServer.English };
  public static string DisplayName(LegacyServer server) {
   switch (server) {
    case LegacyServer.Arabic: return "العربية";
    case LegacyServer.Turkish: return "Türkçe";
    default: return "English";
   }
  }
 }
}
