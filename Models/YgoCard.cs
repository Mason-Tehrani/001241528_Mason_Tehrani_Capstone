using System.Text.Json.Serialization;

namespace _001241528_Mason_Tehrani_Capstone.Models
{
    /**
     * Values used from the data object returned by the YGOPRO API.
     */
    public class YgoCard
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;

        [JsonPropertyName("humanReadableCardType")]
        public string? HumanReadableType { get; set; }

        public string Desc { get; set; } = string.Empty;
        public string? pend_desc { get; set; }
        public int? Atk { get; set; }
        public int? Def { get; set; }
        public int? Level { get; set; }
        public int? Linkval { get; set; }
        public int? scale { get; set; }
        public string Race { get; set; } = string.Empty;
        public string? Attribute { get; set; }

        public List<YgoSet> card_sets { get; set; } = new();
        public List<YgoCardImage> card_images { get; set; } = new();
    }

    /**
     * Structure of the set list items.
     */
    public class YgoSet
    {
        public string set_name { get; set; } = string.Empty;
        public string set_code { get; set; } = string.Empty;
        public string set_rarity { get; set; } = string.Empty;
    }

    /**
     * Structure of the card image list items.
     */
    public class YgoCardImage
    {
        // ID used to identify different card artwork.
        public int id { get; set; }

        public string image_url { get; set; } = string.Empty;
        public string image_url_small { get; set; } = string.Empty;
        public string image_url_cropped { get; set; } = string.Empty;
    }

    /**
     * Valid response from the YgoPro API.
     */
    public class ValidYgoProResponse
    {
        public List<YgoCard> Data { get; set; } = new();
    }

    /**
     * Invalid response from the YgoPro API.
     */
    public class InvalidYgoProResponse
    {
        [JsonPropertyName("error")]
        public string ErrorMsg { get; set; } = string.Empty;
    }

    public class CardImportResult
    {
        public int TotalCardsFromApi { get; set; }

        public int CardsAdded { get; set; }

        public int CardsUpdated { get; set; }

        public int CardsSkipped { get; set; }

        public int ImagesAdded { get; set; }

        public int ImagesSkipped { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}