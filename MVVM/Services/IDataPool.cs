using PUC.CustomResult;
using PUC.MVVM.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PUC.MVVM.Services
{
    public interface IDataPool
    {
        Uri Endpoint { get; set; }
        UtenteM Utente { get; set; }
        AttivitàM Attività { get; set; }
        SellerM Seller { get; set; }
        EnteM Ente { get; set; }
        StudenteM Studente { get; set; }


        Task<Risposta> LoadCategories();

        Task<Risposta> CercaEsercente(string partitaIva);

        Task<Risposta> ConfermaDati(SellerM seller);

        Task<Risposta> Login(UtenteM utente);

        Task<Risposta> InitAppEsercente(UtenteM utente);

        Task<Risposta> InitAppEnte(UtenteM utente);

        Task<Risposta> InitAppStudente(UtenteM utente);

        Task<Risposta> RefreshToken(UtenteM utente);
    }
}
