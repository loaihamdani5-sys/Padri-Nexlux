using TMPro;
using UnityEngine;
using LegacyRP.Configuration;
using LegacyRP.Security;

namespace LegacyRP.Player {
    /// <summary>
    /// Visual-only overhead identity. Role and faction values must be supplied
    /// by a trusted server snapshot; this component grants no permissions.
    /// </summary>
    public sealed class LegacyOverheadNameplate : MonoBehaviour {
        [SerializeField] private TMP_Text playerNameText;
        [SerializeField] private TMP_Text roleText;
        [SerializeField] private TMP_Text factionText;
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private bool billboardToCamera = true;
        [SerializeField] private bool showFactionWhenNone = false;

        private void LateUpdate() {
            if (!billboardToCamera) return;
            if (cameraTransform == null && Camera.main != null)
                cameraTransform = Camera.main.transform;
            if (cameraTransform != null)
                transform.rotation = Quaternion.LookRotation(
                    transform.position - cameraTransform.position, Vector3.up);
        }

        public void ApplyServerIdentity(string displayName, LegacyRole role, LegacyFaction faction) {
            if (playerNameText != null) {
                playerNameText.text = string.IsNullOrWhiteSpace(displayName) ? "Player" : displayName.Trim();
                playerNameText.color = ClientRolePresentation.OverheadNameColor(role);
                playerNameText.fontStyle = role == LegacyRole.Ultimate
                    ? FontStyles.Bold | FontStyles.UpperCase
                    : FontStyles.Bold;
            }

            if (roleText != null) {
                roleText.text = RoleLabel(role);
                roleText.gameObject.SetActive(role != LegacyRole.Player);
                roleText.color = ClientRolePresentation.OverheadNameColor(role);
            }

            if (factionText != null) {
                bool visible = faction != LegacyFaction.None || showFactionWhenNone;
                factionText.gameObject.SetActive(visible);
                factionText.text = FactionLabel(faction);
                factionText.color = LegacyFactionCatalog.DisplayColor(faction);
            }
        }

        private static string RoleLabel(LegacyRole role) {
            switch (role) {
                case LegacyRole.Vip: return "VIP";
                case LegacyRole.Ultimate: return "ULTIMATE";
                case LegacyRole.ServerAdministrator: return "SERVER ADMIN";
                case LegacyRole.SeniorAdministrator: return "SENIOR ADMIN";
                case LegacyRole.DeputyChiefAdministrator: return "DEPUTY CHIEF";
                case LegacyRole.ChiefAdministrator: return "CHIEF ADMIN";
                case LegacyRole.ProjectAdmin: return "PROJECT ADMIN";
                case LegacyRole.ProjectManager: return "PROJECT MANAGER";
                case LegacyRole.ProjectOwner: return "PROJECT OWNER";
                default: return string.Empty;
            }
        }

        private static string FactionLabel(LegacyFaction faction) {
            switch (faction) {
                case LegacyFaction.Police: return "POLICE";
                case LegacyFaction.Army: return "ARMY";
                case LegacyFaction.Hospital: return "HOSPITAL";
                case LegacyFaction.Government: return "GOVERNMENT";
                case LegacyFaction.Media: return "MEDIA";
                case LegacyFaction.FBI: return "FBI";
                case LegacyFaction.LosDiablos: return "LOS DIABLOS";
                case LegacyFaction.CobraKai: return "COBRA KAI";
                case LegacyFaction.SantosCartel: return "SANTOS CARTEL";
                default: return string.Empty;
            }
        }
    }
}