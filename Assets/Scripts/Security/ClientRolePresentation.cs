using UnityEngine;
namespace LegacyRP.Security {
 public enum LegacyRole { Player, Vip, Ultimate, ServerAdministrator, SeniorAdministrator, DeputyChiefAdministrator, ChiefAdministrator, ProjectAdmin, ProjectManager, ProjectOwner }
 /// <summary>Presentation only. The backend must authorize every privileged action.</summary>
 public static class ClientRolePresentation {
  public static Color OverheadNameColor(LegacyRole role) {
   switch (role) {
    case LegacyRole.Vip: return new Color(0.05f, 0.78f, 0.42f);
    case LegacyRole.Ultimate: return new Color(0.72f, 0.86f, 1f);
    case LegacyRole.ServerAdministrator:
    case LegacyRole.SeniorAdministrator:
    case LegacyRole.DeputyChiefAdministrator:
    case LegacyRole.ChiefAdministrator:
    case LegacyRole.ProjectAdmin:
    case LegacyRole.ProjectManager:
    case LegacyRole.ProjectOwner: return new Color(0.95f, 0.12f, 0.16f);
    default: return Color.white;
   }
  }
 }
}
