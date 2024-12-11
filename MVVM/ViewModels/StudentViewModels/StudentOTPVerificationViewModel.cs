using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace PUC.MVVM.ViewModels.StudentViewModels
{
    public class StudentOTPVerificationViewModel : INotifyPropertyChanged
    {

        private string _fullOTP = "";
        public string FullOTP
        {
            get => _fullOTP;
            set
            {
                if (_fullOTP != value)
                {
                    _fullOTP = value;
                    OnPropertyChanged(nameof(FullOTP));
                    UpdateOTPFields();
                }
            }
        }

        public string OTP1 => FullOTP.Length > 0 ? FullOTP[0].ToString() : "";
        public string OTP2 => FullOTP.Length > 1 ? FullOTP[1].ToString() : "";
        public string OTP3 => FullOTP.Length > 2 ? FullOTP[2].ToString() : "";
        public string OTP4 => FullOTP.Length > 3 ? FullOTP[3].ToString() : "";

        public ICommand ResendCommand { get; }

        public StudentOTPVerificationViewModel()
        {
            ResendCommand = new Command(async () => await ResendOTPCode());
        }

        private void UpdateOTPFields()
        {
            OnPropertyChanged(nameof(OTP1));
            OnPropertyChanged(nameof(OTP2));
            OnPropertyChanged(nameof(OTP3));
            OnPropertyChanged(nameof(OTP4));
        }

        public async Task ResendOTPCode() { }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));


    }
}
