using System;
using System.Collections.Generic;
using UnityEngine;

namespace LegacyRP.Localization {
    public enum LegacyTextKey {
        Play, Shop, Discord, Login, Register, Email, Password, PlayerName,
        SelectServer, SelectCharacter, CreateCharacter, Male, Female,
        Health, Armor, Stamina, Phone, Inventory, Interaction, Vehicles,
        Map, Settings, Logout, Connecting, ConnectionFailed, ComingSoon,
        InvalidCredentials, NetworkUnavailable, Confirm, Cancel, Back
    }

    /// <summary>
    /// Lightweight client UI localization for the three approved languages.
    /// This service formats UI text only; it does not translate player-generated content.
    /// </summary>
    public sealed class LegacyLocalizationService : MonoBehaviour {
        private const string PreferenceKey = "legacy.language";
        public static LegacyLocalizationService Instance { get; private set; }
        public static event Action<LegacyLocalizationService> ServiceReady;
        public LegacyLanguage CurrentLanguage { get; private set; } = LegacyLanguage.English;
        public event Action<LegacyLanguage> LanguageChanged;

        private static readonly Dictionary<LegacyLanguage, Dictionary<LegacyTextKey, string>> Text =
            new Dictionary<LegacyLanguage, Dictionary<LegacyTextKey, string>> {
            { LegacyLanguage.English, new Dictionary<LegacyTextKey, string> {
                {LegacyTextKey.Play,"PLAY"},{LegacyTextKey.Shop,"SHOP"},{LegacyTextKey.Discord,"DISCORD"},
                {LegacyTextKey.Login,"LOG IN"},{LegacyTextKey.Register,"CREATE ACCOUNT"},
                {LegacyTextKey.Email,"Email"},{LegacyTextKey.Password,"Password"},{LegacyTextKey.PlayerName,"Player name"},
                {LegacyTextKey.SelectServer,"SELECT SERVER"},{LegacyTextKey.SelectCharacter,"SELECT CHARACTER"},
                {LegacyTextKey.CreateCharacter,"CREATE CHARACTER"},{LegacyTextKey.Male,"Male"},{LegacyTextKey.Female,"Female"},
                {LegacyTextKey.Health,"Health"},{LegacyTextKey.Armor,"Armor"},{LegacyTextKey.Stamina,"Stamina"},
                {LegacyTextKey.Phone,"Phone"},{LegacyTextKey.Inventory,"Inventory"},{LegacyTextKey.Interaction,"Interaction"},
                {LegacyTextKey.Vehicles,"Vehicles"},{LegacyTextKey.Map,"Map"},{LegacyTextKey.Settings,"Settings"},
                {LegacyTextKey.Logout,"Log out"},{LegacyTextKey.Connecting,"Connecting..."},{LegacyTextKey.ConnectionFailed,"Connection failed"},
                {LegacyTextKey.ComingSoon,"Coming soon"},{LegacyTextKey.InvalidCredentials,"Invalid email or password"},
                {LegacyTextKey.NetworkUnavailable,"Network unavailable"},{LegacyTextKey.Confirm,"Confirm"},
                {LegacyTextKey.Cancel,"Cancel"},{LegacyTextKey.Back,"Back"}
            }},
            { LegacyLanguage.Arabic, new Dictionary<LegacyTextKey, string> {
                {LegacyTextKey.Play,"العب"},{LegacyTextKey.Shop,"المتجر"},{LegacyTextKey.Discord,"ديسكورد"},
                {LegacyTextKey.Login,"تسجيل الدخول"},{LegacyTextKey.Register,"إنشاء حساب"},
                {LegacyTextKey.Email,"البريد الإلكتروني"},{LegacyTextKey.Password,"كلمة المرور"},{LegacyTextKey.PlayerName,"اسم اللاعب"},
                {LegacyTextKey.SelectServer,"اختر الخادم"},{LegacyTextKey.SelectCharacter,"اختر الشخصية"},
                {LegacyTextKey.CreateCharacter,"إنشاء شخصية"},{LegacyTextKey.Male,"ذكر"},{LegacyTextKey.Female,"أنثى"},
                {LegacyTextKey.Health,"الصحة"},{LegacyTextKey.Armor,"الدرع"},{LegacyTextKey.Stamina,"الطاقة"},
                {LegacyTextKey.Phone,"الهاتف"},{LegacyTextKey.Inventory,"الحقيبة"},{LegacyTextKey.Interaction,"التفاعل"},
                {LegacyTextKey.Vehicles,"المركبات"},{LegacyTextKey.Map,"الخريطة"},{LegacyTextKey.Settings,"الإعدادات"},
                {LegacyTextKey.Logout,"تسجيل الخروج"},{LegacyTextKey.Connecting,"جارٍ الاتصال..."},{LegacyTextKey.ConnectionFailed,"فشل الاتصال"},
                {LegacyTextKey.ComingSoon,"قريباً"},{LegacyTextKey.InvalidCredentials,"البريد الإلكتروني أو كلمة المرور غير صحيحة"},
                {LegacyTextKey.NetworkUnavailable,"الشبكة غير متاحة"},{LegacyTextKey.Confirm,"تأكيد"},
                {LegacyTextKey.Cancel,"إلغاء"},{LegacyTextKey.Back,"رجوع"}
            }},
            { LegacyLanguage.Turkish, new Dictionary<LegacyTextKey, string> {
                {LegacyTextKey.Play,"OYNA"},{LegacyTextKey.Shop,"MAĞAZA"},{LegacyTextKey.Discord,"DISCORD"},
                {LegacyTextKey.Login,"GİRİŞ YAP"},{LegacyTextKey.Register,"HESAP OLUŞTUR"},
                {LegacyTextKey.Email,"E-posta"},{LegacyTextKey.Password,"Şifre"},{LegacyTextKey.PlayerName,"Oyuncu adı"},
                {LegacyTextKey.SelectServer,"SUNUCU SEÇ"},{LegacyTextKey.SelectCharacter,"KARAKTER SEÇ"},
                {LegacyTextKey.CreateCharacter,"KARAKTER OLUŞTUR"},{LegacyTextKey.Male,"Erkek"},{LegacyTextKey.Female,"Kadın"},
                {LegacyTextKey.Health,"Sağlık"},{LegacyTextKey.Armor,"Zırh"},{LegacyTextKey.Stamina,"Dayanıklılık"},
                {LegacyTextKey.Phone,"Telefon"},{LegacyTextKey.Inventory,"Envanter"},{LegacyTextKey.Interaction,"Etkileşim"},
                {LegacyTextKey.Vehicles,"Araçlar"},{LegacyTextKey.Map,"Harita"},{LegacyTextKey.Settings,"Ayarlar"},
                {LegacyTextKey.Logout,"Çıkış yap"},{LegacyTextKey.Connecting,"Bağlanıyor..."},{LegacyTextKey.ConnectionFailed,"Bağlantı başarısız"},
                {LegacyTextKey.ComingSoon,"Çok yakında"},{LegacyTextKey.InvalidCredentials,"E-posta veya şifre hatalı"},
                {LegacyTextKey.NetworkUnavailable,"Ağ kullanılamıyor"},{LegacyTextKey.Confirm,"Onayla"},
                {LegacyTextKey.Cancel,"İptal"},{LegacyTextKey.Back,"Geri"}
            }}
        };

        private void Awake() {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadSavedLanguage();
            ServiceReady?.Invoke(this);
        }

        public void SetLanguage(LegacyLanguage language) {
            if (!LegacyLanguageCatalog.IsSupported(language)) return;
            if (CurrentLanguage == language) return;
            CurrentLanguage = language;
            PlayerPrefs.SetInt(PreferenceKey, (int)language);
            PlayerPrefs.Save();
            LanguageChanged?.Invoke(language);
        }

        public string Get(LegacyTextKey key) {
            Dictionary<LegacyTextKey, string> language;
            string value;
            if (Text.TryGetValue(CurrentLanguage, out language) && language.TryGetValue(key, out value))
                return value;
            if (Text[LegacyLanguage.English].TryGetValue(key, out value)) return value;
            return key.ToString();
        }

        private void LoadSavedLanguage() {
            int raw = PlayerPrefs.GetInt(PreferenceKey, (int)LegacyLanguage.English);
            LegacyLanguage saved = (LegacyLanguage)raw;
            CurrentLanguage = LegacyLanguageCatalog.IsSupported(saved) ? saved : LegacyLanguage.English;
        }

        private void OnDestroy() {
            if (Instance == this) Instance = null;
        }
    }
}
