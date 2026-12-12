using UnityEngine;
namespace LegacyRP.World {
 public sealed class DayNightCycle : MonoBehaviour {
  [SerializeField] private Light sun;
  [SerializeField, Range(0f, 24f)] private float timeOfDay = 9f;
  [SerializeField] private float fullDayLengthMinutes = 48f;
  [SerializeField] private Gradient ambientTint;
  [SerializeField] private AnimationCurve sunIntensity = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
  private void Update() {
   if (fullDayLengthMinutes > 0f) timeOfDay = (timeOfDay + 24f * Time.deltaTime / (fullDayLengthMinutes * 60f)) % 24f;
   float normalized = timeOfDay / 24f;
   if (sun) {
    sun.transform.rotation = Quaternion.Euler((normalized * 360f) - 90f, 170f, 0f);
    sun.intensity = sunIntensity.Evaluate(Mathf.Clamp01(Mathf.Sin(normalized * Mathf.PI)));
   }
   if (ambientTint != null) RenderSettings.ambientLight = ambientTint.Evaluate(normalized);
  }
  public float TimeOfDay => timeOfDay;
  public void SetTime(float hour) { timeOfDay = Mathf.Repeat(hour, 24f); }
 }
}
