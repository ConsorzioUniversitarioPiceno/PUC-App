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

    #region Shared Methods
        Task<Risposta> Login(UtenteM utente);
        Task<Risposta> Logout();
        Task<Risposta> RefreshToken(string refreshToken);

        #endregion

        #region Seller Methods

        Task<Risposta> LoadSeller(); 
        Task<Risposta> ModifySeller();
        Task<Risposta> LoadCategories(bool isSignUp);
        Task<Risposta> CercaEsercente(string partitaIva);
        Task<Risposta> GetUrlRegolamento(string tipoAccount);
        Task<Risposta> GetUrlInformativa(string tipoAccount);
        Task<Risposta> RegistraEsercente();
        Task<Risposta> LoadAttività();
        Task<Risposta> GetDetailAttività();
        Task<Risposta> AddAttività();
        Task<Risposta> ModifyAttività();
        Task<Risposta> DeleteAttività(AttivitàM deletableAttività);

    #endregion

    #region Ente Methods

    #endregion

    #region Student Methods

    #endregion
    }
}
