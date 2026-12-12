using UnityEngine;
namespace LegacyRP.Core {
 public sealed class GameBootstrap : MonoBehaviour {
  [SerializeField] private bool lockToLandscape = true;
  [SerializeField] private int targetFrameRate = 60;
  private void Awake() {
   DontDestroyOnLoad(gameObject);
   if (lockToLandscape) Screen.orientation = ScreenOrientation.LandscapeLeft;
   Application.targetFrameRate = targetFrameRate;
   QualitySettings.vSyncCount = 0;
   Input.multiTouchEnabled = true;
  }
 }
}
