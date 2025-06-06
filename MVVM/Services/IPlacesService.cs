using PUC.MVVM.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PUC.MVVM.Services
{
    public interface IPlacesService
    {
        Task<List<PlacePrediction>> GetPlacePredictionsAsync(string input);
        Task<PlaceDetails> GetPlaceDetailsAsync(string placeId);
    }
}
