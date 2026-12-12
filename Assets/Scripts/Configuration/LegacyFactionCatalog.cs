using UnityEngine;
namespace LegacyRP.Configuration {
 public enum LegacyFaction { None, Police, Army, Hospital, Government, Media, FBI, LosDiablos, CobraKai, SantosCartel }
 public static class LegacyFactionCatalog {
  public static Color DisplayColor(LegacyFaction faction) {
   switch (faction) {
    case LegacyFaction.LosDiablos: return new Color(1f, 0.78f, 0.05f);
    case LegacyFaction.CobraKai: return new Color(0.12f, 0.72f, 0.28f);
    case LegacyFaction.SantosCartel: return new Color(0.86f, 0.08f, 0.12f);
    default: return Color.white;
   }
  }
  public static bool IsCriminal(LegacyFaction faction) {
   return faction == LegacyFaction.LosDiablos || faction == LegacyFaction.CobraKai || faction == LegacyFaction.SantosCartel;
  }
 }
}
