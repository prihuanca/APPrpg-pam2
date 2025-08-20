using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using AppRpgEtec.Models;
using AppRpgEtec.Services.Usuarios;

namespace AppRpgEtec.ViewModels.Usuarios
{
    public class UsuarioViewModel: BaseViewModel
    {
        public UsuarioViewModel()
        {
            uService = new UsuarioService();
            InicializarCommands();

        }
        public void InicializarCommands()
        {
            AutenticarCommand = new Command(async() => await AutenticarUsuario());
        }
        private UsuarioService uService;
        public ICommand AutenticarCommand { get; set; }

        #region AtributosPropriedade
        private string login = string.Empty;
        private string senha = string.Empty;

        
        public string Login
        { get => login;
            set
            {
                login = value;
                OnPropertyChanged();

            }  
        }
        public string Senha
        { 
            get => senha;
            set
            {
                senha = value;
                OnPropertyChanged();
            }
         }

        
        #endregion


        #region Metodos
            public async Task AutenticarUsuario()
            {
              try 
              {
                Usuario u  = new Usuario();
                u.UserName = Login;
                u.PasswordSttring = Senha;

                Usuario uAutenticado = await uService.PostAutentincarUsuarioAsync(u);

                if (!string.IsNullOrEmpty(uAutenticado.Token))
                {
                    string mensagem = $"Bem-vindo(a) {uAutenticado.UserName}";

                    //GUARDANDO DADOS PARA USSO FUTURO

                    Preferences.Set("UsuarioId", uAutenticado.Id);
                    Preferences.Set("UsuarioUserName", uAutenticado.UserName);
                    Preferences.Set("UsuarioPerfil", uAutenticado.Perfir);
                    Preferences.Set("UsuarioToken", uAutenticado.Token);

                    await Application.Current.MainPage
                        .DisplayAlert("Informção", mensagem, "Ok");

                    Application.Current.MainPage = new MainPage();


                }
                else
                {
                    await Application.Current.MainPage
                        .DisplayAlert("Informação", "Dados incorretos 🤔", "Ok");
                }
                
              }
              catch (Exception ex)  
              {
                await Application.Current.MainPage
                    .DisplayAlert("Informação", ex.Message + ex.InnerException, "Ok");

              }
            }

            #endregion

    }
}
