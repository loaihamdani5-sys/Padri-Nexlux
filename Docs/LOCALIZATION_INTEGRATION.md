# LEGACY RP MOBILE — Localization integration

The client now includes a small UI string catalog for the three approved languages:
- Arabic
- Turkish
- English

## Unity scene setup
1. Add one GameObject named `LegacyLocalization` to the first application scene.
2. Attach `LegacyLocalizationService`; it persists across scene changes.
3. For each localized TMP label, subscribe to `LanguageChanged` and assign its text from `LegacyLocalizationService.Instance.Get(LegacyTextKey.YourKey)`.
4. Initialize labels once after scene load as well as after every language change.
5. Set the Arabic font asset to a TMP font that includes Arabic glyphs. Configure Arabic shaping/right-to-left rendering with a compatible RTL text solution; the catalog identifies Arabic as RTL but does not itself shape Arabic glyphs or reorder mixed-direction text.
6. Keep server selection separate from UI language selection. The approved server list remains Arabic, Turkish, English.

## Example
```csharp
using LegacyRP.Localization;
using TMPro;
using UnityEngine;

public sealed class LocalizedLabel : MonoBehaviour {
    [SerializeField] private TMP_Text label;
    [SerializeField] private LegacyTextKey key;

    private void OnEnable() {
        if (LegacyLocalizationService.Instance != null)
            LegacyLocalizationService.Instance.LanguageChanged += Refresh;
        Refresh(LegacyLocalizationService.Instance != null
            ? LegacyLocalizationService.Instance.CurrentLanguage
            : LegacyLanguage.English);
    }

    private void OnDisable() {
        if (LegacyLocalizationService.Instance != null)
            LegacyLocalizationService.Instance.LanguageChanged -= Refresh;
    }

    private void Refresh(LegacyLanguage language) {
        if (label != null && LegacyLocalizationService.Instance != null)
            label.text = LegacyLocalizationService.Instance.Get(key);
    }
}
```

The catalog stores only UI labels and messages. Player names, chat, organization names, and user-generated content must not be automatically translated.
