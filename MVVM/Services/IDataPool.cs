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
        bool IsAppReady { get; set; }
        Uri Endpoint { get; set; }
        UtenteM Utente { get; set; }
        SellerM Seller { get; set; }
        EnteM Ente { get; set; }
        StudenteM Studente { get; set; }
        PushNotificationM Push { get; set; }

        #region Shared Methods

        void ClearData();
        Task<Risposta> GetUrlRegolamento(string tipoAccount);
        Task<Risposta> GetUrlInformativa(string tipoAccount);
        Task<Risposta> Login(UtenteM utente);
        Task<Risposta> RefreshToken(string refreshToken);
        Task<Risposta> Logout();
        Task<Risposta> SendRecoveryEmail(string email);
        Task<Risposta> DeleteAccount();

        #endregion

        #region Seller Methods

        #region SellerAccesso
        Task<Risposta> LoadCategories(bool isSignUp);
        Task<Risposta> LoadPromoter();
        Task<Risposta> CercaEsercente(string partitaIva);
        Task<Risposta> RegistraEsercente();
        Task<Risposta> CheckAttivazioneEsercente();
        #endregion

        #region SellerProfile
        Task<Risposta> LoadSeller();
        Task<Risposta> ModifySeller();
        #endregion

        #region SellerAttività
        Task<Risposta> LoadAttività();
        Task<Risposta> GetDetailAttività();
        Task<Risposta> AddAttività();
        Task<Risposta> ModifyAttività();
        Task<Risposta> DeleteAttività(AttivitàM deletableAttività);
        Task<Risposta> GetDetailPreview();
        Task<Risposta> GetFotoPreview();

        #endregion

        #region SellerOfferte
        Task<Risposta> LoadOfferte(int page, int size, bool scadute, string chiave, string sort);
        Task<Risposta> AddOfferta();
        Task<Risposta> ModifyOfferta();
        Task<Risposta> DeleteOfferta(OffertaM deletableOfferta);
        #endregion

        #region SellerNotifiche

        Task<Risposta> LoadNotifiche(int page, int size, string chiave);
        Task<Risposta> AddNotifica();
        Task<Risposta> ModifyNotifica();
        Task<Risposta> DeleteNotifica(NotificaM deletableNotifica);

        #endregion

        #region SellerQrCode

        Task<Risposta> VerifyQrCodeSeller(string scannedQrCode);

        #endregion

        Task<Risposta> LoadStatistics();
        #endregion

        #region Ente Methods

        #region Ente SignUp
        Task<Risposta> CercaEnte(string codiceFiscale);
        Task<Risposta> InviaCandidatura();

        #endregion

        Task<Risposta> LoadEnte();
        Task<Risposta> ModifyEnte();

        #region EnteEventi

        Task<Risposta> LoadEventi(int page, int size, string chiave, string sort);
        Task<Risposta> AddEvento();
        Task<Risposta> GetDetailEvento();
        Task<Risposta> ModifyEvento();
        Task<Risposta> DeleteEvento(EventoM deletableEvento);

        #endregion

        Task<Risposta> VerifyQrCodeEnte(string scannedQrCode);

        #region EnteNotifiche

        Task<Risposta> LoadNotificheEnte(int page, int size, string chiave);
        Task<Risposta> AddNotificaEnte();
        Task<Risposta> ModifyNotificaEnte();
        Task<Risposta> DeleteNotificaEnte(NotificaM deletableNotifica);

        #endregion

        #endregion

        #region Student Methods

        Task<Risposta> LoadUni();
        Task<Risposta> RichiediOTP(string email);
        Task<Risposta> ValidaOTP(string otp, string email);
        Task<Risposta> RegistraStudente();
        Task<Risposta> LoadStudente();
        Task<Risposta> LoadBacheca();
        Task<Risposta> SendFeedback();
        Task<Risposta> LoadCategorieStudente();
        Task<Risposta> LoadAttivitàStud(int page, int size, string chiave);
        Task<Risposta> GetDetailAttivitàStud();
        Task<Risposta> GetFotoAttivitàStud();
        Task<Risposta> ChangeLikeStatusAttività(bool oldStatus);
        Task<Risposta> LoadEventoStud(int page, int size, string chiave);
        Task<Risposta> LoadDetailEventoStud();
        Task<Risposta> PrenotaEvento();
        Task<Risposta> CancellaPrenotazione();
        Task<Risposta> GetTokenJWT();
        Task<Risposta> LoadAttivitàFromPosition(string latitude, string longitude, double radius);
        Task<Risposta> LoadEventiFromPosition(string latitude, string longitude, double radius);
        Task<Risposta> LoadCorsiDiStudio();
        Task<Risposta> LoadPreferenze();
        Task<Risposta> ChangePreferenzaStatus(CategorieM preferenza);
        Task<Risposta> ModifyStudente();

        #endregion
    }
}
