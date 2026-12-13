using System;
using UnityEngine;

namespace LegacyRP.UI {
    /// <summary>
    /// Transfer object for one authoritative player HUD update.
    /// Construct this only from a server response that has passed backend/network validation.
    /// Numeric values are sanitized to prevent NaN or infinity reaching UI/gameplay logic.
    /// </summary>
    [Serializable]
    public struct LegacyPlayerHudSnapshot {
        [SerializeField] private float health;
        [SerializeField] private float armor;
        [SerializeField] private float stamina;
        [SerializeField] private int cash;
        [SerializeField] private string playerName;
        [SerializeField] private string serverName;

        public float Health => ClampPercent(health);
        public float Armor => ClampPercent(armor);
        public float Stamina => ClampPercent(stamina);
        public int Cash => Mathf.Max(0, cash);
        public string PlayerName => playerName ?? string.Empty;
        public string ServerName => serverName ?? string.Empty;

        public LegacyPlayerHudSnapshot(float health, float armor, float stamina,
            int cash, string playerName, string serverName) {
            this.health = ClampPercent(health);
            this.armor = ClampPercent(armor);
            this.stamina = ClampPercent(stamina);
            this.cash = Mathf.Max(0, cash);
            this.playerName = playerName ?? string.Empty;
            this.serverName = serverName ?? string.Empty;
        }

        private static float ClampPercent(float value) {
            if (float.IsNaN(value) || float.IsInfinity(value)) return 0f;
            return Mathf.Clamp(value, 0f, 100f);
        }
    }
}
