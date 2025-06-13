using CommunityToolkit.Mvvm.ComponentModel;
using PUC.CustomResult;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PUC.MVVM.Models
{
    public partial class StudenteM : ObservableObject
    {
        [ObservableProperty]
        private string _mainMenuPage;

        [ObservableProperty]
        private string _idStudente;

        [ObservableProperty]
        private string? _nome;

        [ObservableProperty]
        private string? _cognome;

        [ObservableProperty]
        private string? _email;

        [ObservableProperty]
        private string? _password;

        [ObservableProperty]
        private int? _eta;

        [ObservableProperty]
        private string? _indirizzo;

        [ObservableProperty]
        private string? _telefono;

        [ObservableProperty]
        private string? _pathQRCode;

        [ObservableProperty]
        private RegolamentoM _regolamento;

        [ObservableProperty]
        private InformativaM _informativa;

        [ObservableProperty]
        private ObservableCollection<UniversitàM>? _uniList;

        [ObservableProperty]
        private UniversitàM? _selectedUni;

        [ObservableProperty]
        private ObservableCollection<CategorieM>? _categorieList;

        [ObservableProperty]
        private ObservableCollection<CategorieM>? _likedCategorieList;

        [ObservableProperty]
        private ObservableCollection<NotificaM>? _notificheList;

        [ObservableProperty]
        private ObservableCollection<SellerM>? _likedSeller;

        [ObservableProperty]
        private ObservableCollection<EventoM>? _bookedEvents;

    }
}
