using System;
using UnityEngine;

namespace LegacyRP.UI {
    /// <summary>Presentation data for the local player's HUD. Server-authoritative values must be supplied by the game backend.</summary>
    [Serializable]
    public sealed class LegacyPlayerHudState {
        [SerializeField, Range(0f, 100f)] private float health = 100f;
        [SerializeField, Range(0f, 100f)] private float armor;
        [SerializeField, Range(0f, 100f)] private float stamina = 100f;
        [SerializeField] private int cash;
        [SerializeField] private string playerName = "Player";
        [SerializeField] private string serverName = "Arabic";
        public float Health => health;
        public float Armor => armor;
        public float Stamina => stamina;
        public int Cash => cash;
        public string PlayerName => playerName;
        public string ServerName => serverName;
        public void SetVitals(float newHealth, float newArmor, float newStamina) {
            health = Mathf.Clamp(newHealth, 0f, 100f);
            armor = Mathf.Clamp(newArmor, 0f, 100f);
            stamina = Mathf.Clamp(newStamina, 0f, 100f);
        }
        public void SetIdentity(string name, string server) {
            if (!string.IsNullOrWhiteSpace(name)) playerName = name.Trim();
            if (!string.IsNullOrWhiteSpace(server)) serverName = server.Trim();
        }
        public void SetCash(int amount) { cash = Mathf.Max(0, amount); }
    }
}