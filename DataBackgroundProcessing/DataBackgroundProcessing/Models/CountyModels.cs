namespace DataBackgroundProcessing.Models
{
    public class Response
    {
        public List<Feature> features { get; set; }
    }

    public class Feature
    {
        public Attributes attributes { get; set; }
    }
    public class Attributes
    {
        [System.Text.Json.Serialization.JsonPropertyName("population")]
        public int? POPULATION { get; set; }

        [System.Text.Json.Serialization.JsonPropertyName("state_name")]
        public string STATE_NAME { get; set; }
    }
}
