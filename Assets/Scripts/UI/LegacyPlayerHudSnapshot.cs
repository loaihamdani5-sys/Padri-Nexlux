using System;
using UnityEngine;

namespace LegacyRP.UI {
    /// <summary>
    /// Read-only-shaped transfer object for one authoritative player HUD update.
    /// Construct this only from a server response that has passed backend/network validation.
    /// </summary>
    [Serializable]
    public struct LegacyPlayerHudSnapshot {
        [SerializeField] private float health;
        [SerializeField] private float armor;
        [SerializeField] private float stamina;
        [SerializeField] private int cash;
        [SerializeField] private string playerName;
        [SerializeField] private string serverName;

        public float Health => Mathf.Clamp(health, 0f, 100f);
        public float Armor => Mathf.Clamp(armor, 0f, 100f);
        public float Stamina => Mathf.Clamp(stamina, 0f, 100f);
        public int Cash => Mathf.Max(0, cash);
        public string PlayerName => playerName ?? string.Empty;
        public string ServerName => serverName ?? string.Empty;

        public LegacyPlayerHudSnapshot(float health, float armor, float stamina,
            int cash, string playerName, string serverName) {
            this.health = Mathf.Clamp(health, 0f, 100f);
            this.armor = Mathf.Clamp(armor, 0f, 100f);
            this.stamina = Mathf.Clamp(stamina, 0f, 100f);
            this.cash = Mathf.Max(0, cash);
            this.playerName = playerName ?? string.Empty;
            this.serverName = serverName ?? string.Empty;
        }
    }
}
