using System;
using System.Collections.Generic;
using UnityEngine;
using LegacyRP.Configuration;

namespace LegacyRP.Organizations {
    public enum LegacyCriminalOrganizationId {
        LosDiablos,
        CobraKai,
        SantosCartel
    }

    [Serializable]
    public sealed class LegacyCriminalRankDefinition {
        public string RankId;
        public string DisplayName;
        public int Order;
        public LegacyOrganizationPermission Permissions;
    }

    [Serializable]
    public sealed class LegacyCriminalOrganizationDefinition {
        public LegacyCriminalOrganizationId Id;
        public string OrganizationId;
        public string DisplayName;
        public string Tag;
        public string Description;
        public string ColorHex;
        public int DefaultMemberLimit;
        public List<LegacyCriminalRankDefinition> Ranks = new List<LegacyCriminalRankDefinition>();

        public Color DisplayColor {
            get {
                Color color;
                return ColorUtility.TryParseHtmlString(ColorHex, out color) ? color : Color.white;
            }
        }
    }

    /// <summary>
    /// LEGACY RP criminal-organization catalog and safe client request facade.
    /// Membership, permissions, money, territory and war outcomes remain server-authoritative.
    /// </summary>
    public sealed class LegacyCriminalOrganizationSystem : MonoBehaviour {
        [SerializeField] private LegacyOrganizationSystem organizationSystem;
        [SerializeField] private bool allowClientRequests = true;

        private static readonly LegacyOrganizationPermission MemberPermissions =
            LegacyOrganizationPermission.None;

        private static readonly LegacyOrganizationPermission LieutenantPermissions =
            LegacyOrganizationPermission.InviteMembers |
            LegacyOrganizationPermission.RemoveMembers |
            LegacyOrganizationPermission.ManageVehicles;

        private static readonly LegacyOrganizationPermission LeaderPermissions =
            LegacyOrganizationPermission.InviteMembers |
            LegacyOrganizationPermission.RemoveMembers |
            LegacyOrganizationPermission.ManageRanks |
            LegacyOrganizationPermission.ManageTreasury |
            LegacyOrganizationPermission.ManageStash |
            LegacyOrganizationPermission.ManageVehicles |
            LegacyOrganizationPermission.ManageTerritory |
            LegacyOrganizationPermission.DeclareWar |
            LegacyOrganizationPermission.ManageAlliances |
            LegacyOrganizationPermission.EditProfile |
            LegacyOrganizationPermission.ViewAuditLog;

        private static readonly List<LegacyCriminalOrganizationDefinition> Definitions =
            new List<LegacyCriminalOrganizationDefinition> {
                CreateDefinition(
                    LegacyCriminalOrganizationId.LosDiablos,
                    "legacy_gang_los_diablos", "Los Diablos", "DIABLOS",
                    "Criminal organization — yellow identity.", "#FFC70A", 30),
                CreateDefinition(
                    LegacyCriminalOrganizationId.CobraKai,
                    "legacy_gang_cobra_kai", "Cobra Kai", "COBRA",
                    "Criminal organization — green identity.", "#20B84B", 30),
                CreateDefinition(
                    LegacyCriminalOrganizationId.SantosCartel,
                    "legacy_gang_santos_cartel", "Santos Cartel", "SANTOS",
                    "Criminal organization — red identity.", "#DC1728", 30)
            };

        public event Action<string> RequestRejected;

        public IReadOnlyList<LegacyCriminalOrganizationDefinition> Catalog => Definitions;

        private void Awake() {
            if (organizationSystem == null)
                organizationSystem = GetComponent<LegacyOrganizationSystem>();
        }

        public static LegacyCriminalOrganizationDefinition GetDefinition(
            LegacyCriminalOrganizationId id) {
            return Definitions.Find(item => item.Id == id);
        }

        public static LegacyCriminalOrganizationDefinition GetDefinition(string organizationId) {
            return Definitions.Find(item => item.OrganizationId == organizationId);
        }

        public static bool IsCriminalOrganization(LegacyOrganizationSnapshot snapshot) {
            return snapshot != null &&
                snapshot.Type == LegacyOrganizationType.Gang &&
                GetDefinition(snapshot.OrganizationId) != null;
        }

        public List<LegacyOrganizationSnapshot> GetCriminalOrganizations() {
            var result = new List<LegacyOrganizationSnapshot>();
            if (organizationSystem == null || organizationSystem.Organizations == null)
                return result;

            foreach (var snapshot in organizationSystem.Organizations) {
                if (IsCriminalOrganization(snapshot))
                    result.Add(snapshot);
            }
            return result;
        }

        public bool RequestInvite(string organizationId, string characterId) {
            return CanRequest(organizationId) &&
                organizationSystem.RequestInvite(organizationId, characterId);
        }

        public bool RequestRemoveMember(string organizationId, string characterId) {
            return CanRequest(organizationId) &&
                organizationSystem.RequestRemoveMember(organizationId, characterId);
        }

        public bool RequestPromote(string organizationId, string characterId, string rankId) {
            return CanRequest(organizationId) &&
                organizationSystem.RequestPromote(organizationId, characterId, rankId);
        }

        public bool RequestDemote(string organizationId, string characterId, string rankId) {
            return CanRequest(organizationId) &&
                organizationSystem.RequestDemote(organizationId, characterId, rankId);
        }

        public bool RequestDeposit(string organizationId, long amount) {
            return amount > 0 && CanRequest(organizationId) &&
                organizationSystem.RequestDeposit(organizationId, amount);
        }

        public bool RequestWithdraw(string organizationId, long amount) {
            return amount > 0 && CanRequest(organizationId) &&
                organizationSystem.RequestWithdraw(organizationId, amount);
        }

        public bool RequestStash(string organizationId) {
            return CanRequest(organizationId) &&
                organizationSystem != null &&
                organizationSystem.RequestStash(organizationId);
        }

        public bool RequestGarage(string organizationId) {
            return CanRequest(organizationId) &&
                organizationSystem != null &&
                organizationSystem.RequestGarage(organizationId);
        }

        public bool RequestTerritoryAction(string organizationId, string territoryId) {
            if (string.IsNullOrWhiteSpace(territoryId)) return Reject("Invalid territory.");
            return CanRequest(organizationId) &&
                organizationSystem.RequestTerritory(organizationId, territoryId);
        }

        public bool RequestDeclareWar(string organizationId, string targetOrganizationId) {
            if (!IsKnownTarget(targetOrganizationId)) return Reject("Unknown rival organization.");
            return CanRequest(organizationId) &&
                organizationSystem.RequestDeclareWar(organizationId, targetOrganizationId);
        }

        public bool RequestAlliance(string organizationId, string targetOrganizationId) {
            if (!IsKnownTarget(targetOrganizationId)) return Reject("Unknown alliance target.");
            return CanRequest(organizationId) &&
                organizationSystem.RequestAlliance(organizationId, targetOrganizationId);
        }

        public bool RequestLeave(string organizationId) {
            return CanRequest(organizationId) && organizationSystem.RequestLeave(organizationId);
        }

        private bool CanRequest(string organizationId) {
            if (!allowClientRequests) return Reject("Organization requests are disabled.");
            if (organizationSystem == null) return Reject("Organization service is not assigned.");
            if (GetDefinition(organizationId) == null) return Reject("Unknown criminal organization.");
            return true;
        }

        private static bool IsKnownTarget(string organizationId) {
            return GetDefinition(organizationId) != null;
        }

        private bool Reject(string reason) {
            RequestRejected?.Invoke(reason);
            return false;
        }

        private static LegacyCriminalOrganizationDefinition CreateDefinition(
            LegacyCriminalOrganizationId id, string organizationId, string name,
            string tag, string description, string color, int memberLimit) {
            return new LegacyCriminalOrganizationDefinition {
                Id = id,
                OrganizationId = organizationId,
                DisplayName = name,
                Tag = tag,
                Description = description,
                ColorHex = color,
                DefaultMemberLimit = memberLimit,
                Ranks = new List<LegacyCriminalRankDefinition> {
                    new LegacyCriminalRankDefinition {
                        RankId = "member", DisplayName = "Member", Order = 1,
                        Permissions = MemberPermissions
                    },
                    new LegacyCriminalRankDefinition {
                        RankId = "enforcer", DisplayName = "Enforcer", Order = 2,
                        Permissions = LieutenantPermissions
                    },
                    new LegacyCriminalRankDefinition {
                        RankId = "underboss", DisplayName = "Underboss", Order = 3,
                        Permissions = LieutenantPermissions |
                            LegacyOrganizationPermission.ManageTreasury |
                            LegacyOrganizationPermission.ManageStash |
                            LegacyOrganizationPermission.ManageTerritory |
                            LegacyOrganizationPermission.ViewAuditLog
                    },
                    new LegacyCriminalRankDefinition {
                        RankId = "boss", DisplayName = "Boss", Order = 4,
                        Permissions = LeaderPermissions
                    }
                }
            };
        }
    }
}
