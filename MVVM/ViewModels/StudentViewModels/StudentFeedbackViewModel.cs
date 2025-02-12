using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PUC.MVVM.ViewModels.StudentViewModels
{
    public partial class StudentFeedbackViewModel : ObservableObject
    {
        [ObservableProperty]
        private int _rating;

        public string Star1Color => Rating >= 1 ? "#FFD700" : "#D3D3D3";
        public string Star2Color => Rating >= 2 ? "#FFD700" : "#D3D3D3";
        public string Star3Color => Rating >= 3 ? "#FFD700" : "#D3D3D3";
        public string Star4Color => Rating >= 4 ? "#FFD700" : "#D3D3D3";
        public string Star5Color => Rating >= 5 ? "#FFD700" : "#D3D3D3";

        partial void OnRatingChanged(int value)
        {
            OnPropertyChanged(nameof(Star1Color));
            OnPropertyChanged(nameof(Star2Color));
            OnPropertyChanged(nameof(Star3Color));
            OnPropertyChanged(nameof(Star4Color));
            OnPropertyChanged(nameof(Star5Color));
        }

        [RelayCommand]
        private void SetRating(string rating)
        {
            if (int.TryParse(rating, out int result))
            {
                Rating = result;
            }
        }
    }
}

