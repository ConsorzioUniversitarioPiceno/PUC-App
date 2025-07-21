using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace PUC.MVVM.Models
{
    public class PlaceAutocompleteResponse
    {
        public List<PlacePrediction> Predictions { get; set; } = new();
        public string Status { get; set; }
    }

    public class PlacePrediction
    {
        public string Description { get; set; }
        [JsonPropertyName("place_id")]
        public string PlaceId { get; set; }
        [JsonPropertyName("structured_formatting")]
        public StructuredFormatting StructuredFormatting { get; set; }
    }

    public class StructuredFormatting
    {
        [JsonPropertyName("main_text")]
        public string MainText { get; set; }
        [JsonPropertyName("secondary_text")]
        public string SecondaryText { get; set; }
    }

    public class PlaceDetailsResponse
    {
        public PlaceDetails Result { get; set; }
        public string Status { get; set; }
    }

    public class PlaceDetails
    {
        [JsonPropertyName("formatted_address")]
        public string FormattedAddress { get; set; }

        [JsonPropertyName("address_components")]
        public List<AddressComponent> AddressComponents { get; set; }

        public Geometry Geometry { get; set; }
    }

    public class AddressComponent
    {
        [JsonPropertyName("long_name")]
        public string LongName { get; set; }

        [JsonPropertyName("short_name")]
        public string ShortName { get; set; }

        public List<string> Types { get; set; }
    }

    public class Geometry
    {
        public Location Location { get; set; }
    }

    public class Location
    {
        public double Lat { get; set; }
        public double Lng { get; set; }
    }
}
