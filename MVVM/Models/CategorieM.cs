using CommunityToolkit.Mvvm.ComponentModel;

namespace PUC.MVVM.Models
{
    public partial class CategorieM : ObservableObject
    {
        [ObservableProperty]
        private int _idCategoria;

        [ObservableProperty]
        private string? _nomeCategoria;
    }

}