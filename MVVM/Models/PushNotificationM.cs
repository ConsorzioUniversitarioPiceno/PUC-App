using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PUC.MVVM.Models
{
    public partial class PushNotificationM : ObservableObject
    {
        [ObservableProperty]
        private bool _isFromNotification;

        [ObservableProperty]
        private string? _tipo;

        [ObservableProperty]
        private string? _id;
    }
}
