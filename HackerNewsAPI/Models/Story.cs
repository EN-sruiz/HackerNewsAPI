using Newtonsoft.Json;

namespace HackerNewsAPI.Models
{
    public class Story
    {
        [JsonProperty("by")]
        public string By { set; get; }

        [JsonProperty("descendants")]
        public int? Descendants { set; get; }

        [JsonProperty("id")]
        public int? Id { set; get; }

        [JsonProperty("kids")]
        public List<int?> Kids { set; get; }

        [JsonProperty("score")]
        public int? Score { set; get; }

        [JsonProperty("time")]
        public int? Time { set; get; }

        [JsonProperty("title")]
        public string Title { set; get; }

        [JsonProperty("type")]
        public string Type { set; get; }

        [JsonProperty("url")]
        public string Url { set; get; }
    }
}