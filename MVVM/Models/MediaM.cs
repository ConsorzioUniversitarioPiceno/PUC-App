using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PUC.MVVM.Models
{
    public partial class MediaM : ObservableObject
    {

        [ObservableProperty]
        private Guid _idMedia;

        [ObservableProperty]
        private string? _mediaName;

        [ObservableProperty]
        private string? _mediaPath;

    }
}
