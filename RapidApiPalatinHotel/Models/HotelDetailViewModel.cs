using Newtonsoft.Json;

namespace RapidApiPalatinHotel.Models
{
    public class HotelDetailViewModel
    {
        public int hotel_id { get; set; }

        [JsonProperty("name")]
        public string hotel_name { get; set; }
        public string url { get; set; }
        public double review_score { get; set; }
        public string review_score_word { get; set; }
        public string main_photo_url { get; set; }
    }
}
