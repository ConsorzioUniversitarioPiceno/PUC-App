using CommunityToolkit.Mvvm.ComponentModel;
using PUC.CustomResult;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PUC.MVVM.Models
{
    public partial class StudenteM : ObservableObject
    {

        [ObservableProperty]
        private Guid _idStudente;

        [ObservableProperty]
        private string? _nome;

        [ObservableProperty]
        private string? _cognome;

        [ObservableProperty]
        private string? _università;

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
        private string? _corsoDiLaurea;

        [ObservableProperty]
        private string? _pathQRCode;

        [ObservableProperty]
        private List<string>? _categorieDiInteresse;

        [ObservableProperty]
        private List<NotificaM>? _notificheList;

        [ObservableProperty]
        private List<SellerM>? _likedSeller;

        [ObservableProperty]
        private List<EventoM>? _bookedEvents;

    }

    public class StudenteApiResult
    {
        public bool Esito { get; set; }
        public StudenteM RisultatoStudente { get; set; }
        public Errore Errore { get; set; }
    }

}
