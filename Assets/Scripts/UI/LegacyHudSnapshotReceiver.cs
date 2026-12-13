using System;
using UnityEngine;

namespace LegacyRP.UI {
    /// <summary>
    /// Accepts ordered HUD snapshots from the networking adapter.
    /// Call Receive only after the transport/backend has authenticated the message
    /// and verified that it belongs to the currently selected local character.
    /// </summary>
    public sealed class LegacyHudSnapshotReceiver : MonoBehaviour {
        [SerializeField] private LegacyMobileHudController hud;
        [SerializeField] private LegacyRP.Player.LegacyPlayerLifeController lifeController;
        private long lastSequence = -1;
        private bool hasSnapshot;

        public event Action<LegacyPlayerHudSnapshot> SnapshotAccepted;

        public bool Receive(long sequence, LegacyPlayerHudSnapshot snapshot) {
            if (hud == null || sequence < 0 || (hasSnapshot && sequence <= lastSequence))
                return false;

            hud.ApplySnapshot(snapshot);
            if (lifeController != null) lifeController.ApplyAuthoritativeSnapshot(snapshot);
            lastSequence = sequence;
            hasSnapshot = true;
            SnapshotAccepted?.Invoke(snapshot);
            return true;
        }

        public void ResetStream() {
            lastSequence = -1;
            hasSnapshot = false;
        }
    }
}
