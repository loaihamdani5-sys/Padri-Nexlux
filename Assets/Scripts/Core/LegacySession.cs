using System;
using LegacyRP.Configuration;

namespace LegacyRP.Core {
    public enum LegacyFlowState {
        SignedOut,
        Authenticated,
        ServerSelected,
        CharacterSelected,
        InWorld
    }

    [Serializable]
    public sealed class LegacyCharacterProfile {
        public string CharacterId { get; private set; }
        public string DisplayName { get; private set; }
        public bool IsFemale { get; private set; }

        public LegacyCharacterProfile(string characterId, string displayName, bool isFemale) {
            if (string.IsNullOrWhiteSpace(characterId))
                throw new ArgumentException("Character ID is required.", nameof(characterId));
            if (string.IsNullOrWhiteSpace(displayName))
                throw new ArgumentException("Character display name is required.", nameof(displayName));
            CharacterId = characterId.Trim();
            DisplayName = displayName.Trim();
            IsFemale = isFemale;
        }
    }

    /// <summary>
    /// Client-side navigation state only. Authentication and ownership must be
    /// verified by a trusted backend; never treat this class as an authority.
    /// Passwords and access tokens are deliberately not stored here.
    /// </summary>
    public sealed class LegacySession {
        public LegacyFlowState State { get; private set; } = LegacyFlowState.SignedOut;
        public string AccountId { get; private set; }
        public string AccountDisplayName { get; private set; }
        public LegacyServer? SelectedServer { get; private set; }
        public LegacyCharacterProfile SelectedCharacter { get; private set; }

        public event Action<LegacyFlowState> StateChanged;

        public bool SetAuthenticatedAccount(string accountId, string displayName) {
            if (State != LegacyFlowState.SignedOut ||
                string.IsNullOrWhiteSpace(accountId) ||
                string.IsNullOrWhiteSpace(displayName))
                return false;

            AccountId = accountId.Trim();
            AccountDisplayName = displayName.Trim();
            ChangeState(LegacyFlowState.Authenticated);
            return true;
        }

        public bool SelectServer(LegacyServer server) {
            if (State != LegacyFlowState.Authenticated &&
                State != LegacyFlowState.ServerSelected)
                return false;

            bool available = false;
            foreach (LegacyServer item in LegacyServerCatalog.AvailableServers) {
                if (item == server) { available = true; break; }
            }
            if (!available) return false;

            SelectedServer = server;
            SelectedCharacter = null;
            ChangeState(LegacyFlowState.ServerSelected);
            return true;
        }

        public bool SelectCharacter(LegacyCharacterProfile character) {
            if (State != LegacyFlowState.ServerSelected || character == null)
                return false;

            SelectedCharacter = character;
            ChangeState(LegacyFlowState.CharacterSelected);
            return true;
        }

        public bool EnterWorld() {
            if (State != LegacyFlowState.CharacterSelected ||
                SelectedServer == null || SelectedCharacter == null)
                return false;

            ChangeState(LegacyFlowState.InWorld);
            return true;
        }

        public void SignOut() {
            AccountId = null;
            AccountDisplayName = null;
            SelectedServer = null;
            SelectedCharacter = null;
            ChangeState(LegacyFlowState.SignedOut);
        }

        private void ChangeState(LegacyFlowState next) {
            State = next;
            StateChanged?.Invoke(State);
        }
    }
}