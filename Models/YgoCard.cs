namespace _001241528_Mason_Tehrani_Capstone.Models
{
    /**
     * values used from the data object returned by the YGOPRO API.
     */
    public class YgoCard
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Desc { get; set; }
        public string? pend_desc { get; set; }
        public int? Atk { get; set; }
        public int? Def { get; set; }
        public int? Level { get; set; }
        public int? Linkval { get; set; }
        public int? scale { get; set; }
        public string Race { get; set; }
        public string? Attribute { get; set; }
        public List<YgoSet> card_sets { get; set; }
        public List<YgoCardImage> card_images { get; set; }

    }

    /**
     * structure of the set list items
     */
    public class YgoSet
    {
        public string set_name { get; set; }
        public string set_code { get; set; }
        public string set_rarity { get; set; }
    }

    /**
     * structure of the card image list items
     */
    public class YgoCardImage 
    {
        //Id needed for when searched by names to account for different
        public int id { get; set; }
        public string image_url { get; set; }
        public string image_url_small { get; set; }
        public string image_url_cropped { get; set; }

    }

    /**
     * valid response from the YgoPro API.
     */
    public class ValidYgoProResponse
    {
        public List<YgoCard> Data { get; set; }
    }

    /**
     * invalid response from the YgoPro API.
     * currently not used, but added for time being and will be removed later on if not used
     */
    public class InvalidYgoProResponse
    {
        public string ErrorMsg { get; set; }
    }
}
