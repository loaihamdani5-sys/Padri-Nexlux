using System;
using LegacyRP.UI;
using UnityEngine;

namespace LegacyRP.Player {
    /// <summary>
    /// Local presentation of server-authoritative alive/dead state.
    /// It never restores health or respawns a character locally.
    /// </summary>
    public sealed class LegacyPlayerLifeController : MonoBehaviour {
        [SerializeField] private ThirdPersonController movement;
        [SerializeField] private LegacyRP.UI.MobilePlayerInputBridge inputBridge;
        [SerializeField, Min(0f)] private float deathThreshold = 0.01f;

        public bool IsDead { get; private set; }
        public event Action<bool> LifeStateChanged;
        public event Action RespawnRequested;

        public void ApplyAuthoritativeSnapshot(LegacyPlayerHudSnapshot snapshot) {
            SetDead(snapshot.Health <= deathThreshold);
        }

        public void RequestRespawn() {
            if (!IsDead) return;
            RespawnRequested?.Invoke();
        }

        private void OnEnable() {
            if (inputBridge != null) inputBridge.SetGameplayInputEnabled(!IsDead);
        }

        private void SetDead(bool dead) {
            if (IsDead == dead) return;
            IsDead = dead;
            if (movement != null) movement.enabled = !dead;
            if (inputBridge != null) {
                inputBridge.SetGameplayInputEnabled(!dead);
                inputBridge.SetSprint(false);
            }
            LifeStateChanged?.Invoke(IsDead);
        }

        private void OnDisable() {
            if (inputBridge != null) {
                inputBridge.SetGameplayInputEnabled(false);
                inputBridge.SetSprint(false);
            }
        }
    }
}
