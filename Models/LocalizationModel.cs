using System.Collections.Generic;
using Comfort.Common;
using EFT.Settings;
using FastSellInFlea.Utils;

namespace FastSellInFlea.Models
{
    /// <summary>
    /// Model for getting localization
    /// </summary>
    public class LocalizationModel
    {
        private Dictionary<string, string> LocalizationAddOffer = new Dictionary<string, string>
        {
            { "ch", "已添加报价，金额 {0}" },
            { "cz", "Nabídka přidána za {0}" },
            { "en", "Offer added for {0}" },
            { "fr", "Offre ajoutée pour {0}" },
            { "ge", "Angebot hinzugefügt für {0}" },
            { "hu", "Ajánlat hozzáadva {0} értékben" },
            { "it", "Offerta aggiunta per {0}" },
            { "jp", "{0} でオファーが追加されました" },
            { "kr", "{0}로 오퍼가 추가되었습니다" },
            { "pl", "Dodano ofertę za {0}" },
            { "po", "Oferta adicionada por {0}" },
            { "sk", "Ponuka pridaná za {0}" },
            { "es", "Oferta añadida por {0}" },
            { "es-mx", "Oferta añadida por {0}" },
            { "tu", "{0} karşılığında teklif eklendi" },
            { "ru", "Добавлен лот за {0}" },
            { "ro", "Ofertă adăugată pentru {0}" }
        };
        
        private Dictionary<string, string> LocalizationErrorAddOffer = new Dictionary<string, string>
        {
            { "ch", "添加报价时出错" },
            { "cz", "Chyba při přidávání nabídky" },
            { "en", "Error when adding offer" },
            { "fr", "Erreur lors de l'ajout d'une offre" },
            { "ge", "Fehler beim Hinzufügen des Angebots" },
            { "hu", "Hiba az ajánlat hozzáadásakor" },
            { "it", "Errore durante l'aggiunta dell'offerta" },
            { "jp", "オファーの追加中にエラーが発生しました" },
            { "kr", "오퍼 추가 중 오류가 발생했습니다" },
            { "pl", "Błąd podczas dodawania oferty" },
            { "po", "Erro ao adicionar a oferta" },
            { "sk", "Chyba pri pridávaní ponuky" },
            { "es", "Error al añadir la oferta" },
            { "es-mx", "Error al añadir la oferta" },
            { "tu", "Teklif eklenirken hata oluştu" },
            { "ru", "Ошибка при добавлении лота" },
            { "ro", "Eroare la adăugarea ofertei" }
        };
        
        public static LocalizationModel Instance { get; private set; }

        private string CurrentLanguage()
        {
            var language = Singleton<SettingsManager>.Instance?.Game?.Settings?.Language?.Value;
            return string.IsNullOrEmpty(language) ? "en" : language;
        }
        
        public static LocalizationModel Create()
        {
            if (Instance != null)
            {
                return Instance;
            }
            return Instance = new LocalizationModel();
        }

        /// <summary>
        /// Get locale text for needly type. See lang in game settings.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="price"></param>
        /// <returns></returns>
        public string GetLocaleText(TypeText type, double price = 0.0)
        {
            if (type == TypeText.AddOffer)
            {
                if (LocalizationAddOffer.TryGetValue(CurrentLanguage(), out var addOfferLocale))
                {
                    return string.Format(addOfferLocale, FleaUtils.FormatPrice(price));
                }
                return string.Format(LocalizationAddOffer["en"], FleaUtils.FormatPrice(price)); // fallback to English
            }
            else if(type == TypeText.ErrorAddOffer)
            {
                if (LocalizationErrorAddOffer.TryGetValue(CurrentLanguage(), out var addOfferLocale))
                {
                    return addOfferLocale;
                }

                return LocalizationErrorAddOffer["en"]; // fallback to English
            }

            return "Error. Can`t get locale";
        }
    }

    public enum TypeText
    {
        AddOffer,
        ErrorAddOffer
    }
}
