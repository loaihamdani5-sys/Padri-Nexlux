using System;
using System.Collections.Generic;
using UnityEngine;

namespace LegacyRP.Organizations {
    public enum LegacyOrganizationType { Gang, Family }

    [Flags]
    public enum LegacyOrganizationPermission {
        None = 0,
        InviteMembers = 1 << 0,
        RemoveMembers = 1 << 1,
        ManageRanks = 1 << 2,
        ManageTreasury = 1 << 3,
        ManageStash = 1 << 4,
        ManageVehicles = 1 << 5,
        ManageTerritory = 1 << 6,
        DeclareWar = 1 << 7,
        ManageAlliances = 1 << 8,
        EditProfile = 1 << 9,
        ViewAuditLog = 1 << 10,
        All = ~0
    }

    [Serializable]
    public sealed class LegacyOrganizationRank {
        public string RankId;
        public string DisplayName;
        public int Order;
        public LegacyOrganizationPermission Permissions;
    }

    [Serializable]
    public sealed class LegacyOrganizationMember {
        public string CharacterId;
        public string DisplayName;
        public string RankId;
        public bool IsOnline;
        public long JoinedAtUnix;
        public int Contribution;
    }

    [Serializable]
    public sealed class LegacyOrganizationSnapshot {
        public string OrganizationId;
        public string DisplayName;
        public string Tag;
        public LegacyOrganizationType Type;
        public string OwnerCharacterId;
        public string Description;
        public string LogoUrl;
        public string ColorHex;
        public int MemberLimit;
        public long TreasuryBalance;
        public int Reputation;
        public int Level;
        public List<LegacyOrganizationRank> Ranks = new List<LegacyOrganizationRank>();
        public List<LegacyOrganizationMember> Members = new List<LegacyOrganizationMember>();
        public List<string> TerritoryIds = new List<string>();
    }

    public enum LegacyOrganizationAction {
        Invite, AcceptInvite, DeclineInvite, RemoveMember, PromoteMember,
        DemoteMember, TransferOwnership, Deposit, Withdraw, RequestStash,
        RequestGarage, CreateOrganization, DisbandOrganization,
        DeclareWar, ProposeAlliance, LeaveOrganization, UpdateProfile, RequestTerritory
    }

    [Serializable]
    public sealed class LegacyOrganizationActionRequest {
        public LegacyOrganizationAction Action;
        public string OrganizationId;
        public string TargetCharacterId;
        public string RankId;
        public long Amount;
        public string Text;
        public string RequestId;
    }

    /// <summary>
    /// Client-side organization UI contract for gangs and player families.
    /// The server must authorize every request and provide authoritative snapshots.
    /// This component never changes membership, money, rank, territory or ownership locally.
    /// </summary>
    public sealed class LegacyOrganizationSystem : MonoBehaviour {
        [SerializeField] private string localCharacterId;
        [SerializeField] private List<LegacyOrganizationSnapshot> organizations =
            new List<LegacyOrganizationSnapshot>();

        public IReadOnlyList<LegacyOrganizationSnapshot> Organizations => organizations;
        public event Action<IReadOnlyList<LegacyOrganizationSnapshot>> OrganizationsChanged;
        public event Action<LegacyOrganizationActionRequest> ActionRequested;

        public LegacyOrganizationSnapshot Find(string organizationId) {
            if (string.IsNullOrWhiteSpace(organizationId)) return null;
            return organizations.Find(x => x != null && x.OrganizationId == organizationId);
        }

        public LegacyOrganizationSnapshot FindByMember(string characterId) {
            if (string.IsNullOrWhiteSpace(characterId)) return null;
            return organizations.Find(org => org != null && org.Members != null &&
                org.Members.Exists(member => member != null && member.CharacterId == characterId));
        }

        public LegacyOrganizationSnapshot GetMyOrganization() =>
            FindByMember(localCharacterId);

        /// <summary>Call only with a verified snapshot received from the trusted backend.</summary>
        public void ApplyAuthoritativeSnapshot(List<LegacyOrganizationSnapshot> snapshot) {
            organizations = snapshot ?? new List<LegacyOrganizationSnapshot>();
            organizations.RemoveAll(x => x == null || string.IsNullOrWhiteSpace(x.OrganizationId));
            OrganizationsChanged?.Invoke(organizations);
        }

        public void SetLocalCharacter(string characterId) {
            localCharacterId = string.IsNullOrWhiteSpace(characterId) ? null : characterId.Trim();
        }

        public bool RequestInvite(string organizationId, string targetCharacterId) =>
            Send(LegacyOrganizationAction.Invite, organizationId, targetCharacterId);

        public bool RequestAcceptInvite(string organizationId) =>
            Send(LegacyOrganizationAction.AcceptInvite, organizationId);

        public bool RequestDeclineInvite(string organizationId) =>
            Send(LegacyOrganizationAction.DeclineInvite, organizationId);

        public bool RequestRemoveMember(string organizationId, string targetCharacterId) =>
            Send(LegacyOrganizationAction.RemoveMember, organizationId, targetCharacterId);

        public bool RequestPromote(string organizationId, string targetCharacterId, string rankId) =>
            Send(LegacyOrganizationAction.PromoteMember, organizationId, targetCharacterId, rankId);

        public bool RequestDemote(string organizationId, string targetCharacterId, string rankId) =>
            Send(LegacyOrganizationAction.DemoteMember, organizationId, targetCharacterId, rankId);

        public bool RequestTransferOwnership(string organizationId, string targetCharacterId) =>
            Send(LegacyOrganizationAction.TransferOwnership, organizationId, targetCharacterId);

        public bool RequestDeposit(string organizationId, long amount) =>
            amount > 0 && Send(LegacyOrganizationAction.Deposit, organizationId, amount: amount);

        public bool RequestWithdraw(string organizationId, long amount) =>
            amount > 0 && Send(LegacyOrganizationAction.Withdraw, organizationId, amount: amount);

        public bool RequestStash(string organizationId) =>
            Send(LegacyOrganizationAction.RequestStash, organizationId);

        public bool RequestGarage(string organizationId) =>
            Send(LegacyOrganizationAction.RequestGarage, organizationId);

        public bool RequestTerritory(string organizationId, string territoryId) =>
            !string.IsNullOrWhiteSpace(territoryId) &&
            Send(LegacyOrganizationAction.RequestTerritory, organizationId, text: territoryId.Trim());

        public bool RequestLeave(string organizationId) =>
            Send(LegacyOrganizationAction.LeaveOrganization, organizationId);

        public bool RequestDisband(string organizationId) =>
            Send(LegacyOrganizationAction.DisbandOrganization, organizationId);

        public bool RequestDeclareWar(string organizationId, string targetOrganizationId) =>
            Send(LegacyOrganizationAction.DeclareWar, organizationId, targetOrganizationId);

        public bool RequestAlliance(string organizationId, string targetOrganizationId) =>
            Send(LegacyOrganizationAction.ProposeAlliance, organizationId, targetOrganizationId);

        public bool RequestUpdateProfile(string organizationId, string displayName,
            string description, string colorHex, string logoUrl) {
            if (string.IsNullOrWhiteSpace(displayName)) return false;
            return Send(LegacyOrganizationAction.UpdateProfile, organizationId,
                text: JsonUtility.ToJson(new ProfilePayload {
                    DisplayName = displayName.Trim(),
                    Description = description ?? string.Empty,
                    ColorHex = colorHex ?? string.Empty,
                    LogoUrl = logoUrl ?? string.Empty
                }));
        }

        private bool Send(LegacyOrganizationAction action, string organizationId,
            string targetCharacterId = null, string rankId = null, long amount = 0, string text = null) {
            if (string.IsNullOrWhiteSpace(organizationId) || ActionRequested == null) return false;
            ActionRequested.Invoke(new LegacyOrganizationActionRequest {
                Action = action,
                OrganizationId = organizationId.Trim(),
                TargetCharacterId = targetCharacterId,
                RankId = rankId,
                Amount = amount,
                Text = text,
                RequestId = Guid.NewGuid().ToString("N")
            });
            return true;
        }

        [Serializable]
        private sealed class ProfilePayload {
            public string DisplayName;
            public string Description;
            public string ColorHex;
            public string LogoUrl;
        }
    }
}
