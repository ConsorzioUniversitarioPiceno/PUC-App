using PUC.MVVM.Models;
using System.Reflection.Metadata;
using System.Text.Json;
using Constants = PUC.MVVM.Utilities.Constants;

namespace PUC.MVVM.Services
{
    public class PlacesService : IPlacesService
    {
        private readonly HttpClient _httpClient;
        private readonly string apiKey = Constants.KeyApiPlace; 
        private const string BaseUrl = "https://maps.googleapis.com/maps/api/place";

        public PlacesService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<PlacePrediction>> GetPlacePredictionsAsync(string input)
        {
            if (string.IsNullOrWhiteSpace(input) || input.Length < 3)
                return new List<PlacePrediction>();

            try
            {
                var url = $"{BaseUrl}/autocomplete/json?input={Uri.EscapeDataString(input)}&components=country:it&language=it&key={apiKey}";

                var response = await _httpClient.GetAsync(url);
                var json = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<PlaceAutocompleteResponse>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return result?.Predictions ?? new List<PlacePrediction>();
            }
            catch (Exception ex)
            {
                // Log dell'errore
                Console.WriteLine($"Errore nel recupero delle predizioni: {ex.Message}");
                return new List<PlacePrediction>();
            }
        }

        public async Task<PlaceDetails> GetPlaceDetailsAsync(string placeId)
        {
            try
            {
                var url = $"{BaseUrl}/details/json?place_id={placeId}&fields=formatted_address,address_components,geometry&language=it&key={apiKey}";

                var response = await _httpClient.GetAsync(url);
                var json = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<PlaceDetailsResponse>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return result?.Result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Errore nel recupero dei dettagli: {ex.Message}");
                return null;
            }
        }
    }
}
