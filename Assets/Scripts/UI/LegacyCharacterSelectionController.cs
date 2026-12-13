using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using LegacyRP.Core;
using LegacyRP.Localization;

namespace LegacyRP.UI {
    /// <summary>
    /// Presents character profiles supplied by the trusted account service.
    /// This component does not create, persist, or authorize characters itself.
    /// </summary>
    public sealed class LegacyCharacterSelectionController : MonoBehaviour {
        [Serializable]
        public sealed class CharacterOption {
            public string characterId;
            public string displayName;
            public bool isFemale;
        }

        [Header("UI")]
        [SerializeField] private TMP_Dropdown characterDropdown;
        [SerializeField] private Button confirmButton;
        [SerializeField] private TMP_Text characterDetailsText;
        [SerializeField] private TMP_Text statusText;

        [Header("Profiles supplied by account/backend layer")]
        [SerializeField] private List<CharacterOption> availableCharacters = new List<CharacterOption>();

        private LegacySession session;
        private bool initialized;

        public event Action<LegacyCharacterProfile> CharacterConfirmed;

        /// <summary>
        /// Inject the active session and the character list returned by the backend.
        /// Never populate this list with client-invented ownership data in production.
        /// </summary>
        public void Initialize(LegacySession activeSession, IReadOnlyList<CharacterOption> profiles) {
            if (activeSession == null) throw new ArgumentNullException(nameof(activeSession));
            if (profiles == null) throw new ArgumentNullException(nameof(profiles));
            session = activeSession;
            availableCharacters.Clear();
            for (int i = 0; i < profiles.Count; i++) {
                CharacterOption profile = profiles[i];
                if (profile == null || string.IsNullOrWhiteSpace(profile.characterId) ||
                    string.IsNullOrWhiteSpace(profile.displayName))
                    continue;
                availableCharacters.Add(new CharacterOption {
                    characterId = profile.characterId.Trim(),
                    displayName = profile.displayName.Trim(),
                    isFemale = profile.isFemale
                });
            }
            BuildDropdown();
            initialized = true;
            RefreshDetails();
            SetStatus(availableCharacters.Count == 0
                ? "No characters are available for this account."
                : "Choose a character to continue.");
        }

        private void Awake() {
            if (confirmButton != null)
                confirmButton.onClick.AddListener(ConfirmCharacter);
            if (characterDropdown != null)
                characterDropdown.onValueChanged.AddListener(OnCharacterChanged);
        }

        private void OnDestroy() {
            if (confirmButton != null)
                confirmButton.onClick.RemoveListener(ConfirmCharacter);
            if (characterDropdown != null)
                characterDropdown.onValueChanged.RemoveListener(OnCharacterChanged);
        }

        private void BuildDropdown() {
            if (characterDropdown == null) return;
            List<TMP_Dropdown.OptionData> options = new List<TMP_Dropdown.OptionData>();
            foreach (CharacterOption profile in availableCharacters)
                options.Add(new TMP_Dropdown.OptionData(profile.displayName));
            characterDropdown.ClearOptions();
            characterDropdown.AddOptions(options);
            characterDropdown.SetValueWithoutNotify(0);
            characterDropdown.RefreshShownValue();
            characterDropdown.interactable = availableCharacters.Count > 0;
            if (confirmButton != null)
                confirmButton.interactable = availableCharacters.Count > 0;
        }

        private void OnCharacterChanged(int index) {
            RefreshDetails();
        }

        public void ConfirmCharacter() {
            if (!initialized || session == null) {
                SetStatus("Character selection is not initialized.");
                return;
            }
            int index = characterDropdown != null ? characterDropdown.value : 0;
            if (index < 0 || index >= availableCharacters.Count) {
                SetStatus("Choose an available character.");
                return;
            }
            CharacterOption option = availableCharacters[index];
            LegacyCharacterProfile selected = new LegacyCharacterProfile(
                option.characterId, option.displayName, option.isFemale);
            if (!session.SelectCharacter(selected)) {
                SetStatus("Select a server before choosing a character.");
                return;
            }
            SetStatus("Character selected: " + selected.DisplayName);
            CharacterConfirmed?.Invoke(selected);
        }

        private void RefreshDetails() {
            if (characterDetailsText == null || !initialized) return;
            int index = characterDropdown != null ? characterDropdown.value : 0;
            if (index < 0 || index >= availableCharacters.Count) {
                characterDetailsText.text = string.Empty;
                return;
            }
            CharacterOption option = availableCharacters[index];
            LegacyLanguage language = LegacyLocalizationService.Instance != null
                ? LegacyLocalizationService.Instance.CurrentLanguage
                : LegacyLanguage.English;
            string gender;
            switch (language) {
                case LegacyLanguage.Arabic: gender = option.isFemale ? "أنثى" : "ذكر"; break;
                case LegacyLanguage.Turkish: gender = option.isFemale ? "Kadın" : "Erkek"; break;
                default: gender = option.isFemale ? "Female" : "Male"; break;
            }
            characterDetailsText.text = option.displayName + "  •  " + gender;
        }

        private void SetStatus(string message) {
            if (statusText != null) statusText.text = message;
        }
    }
}