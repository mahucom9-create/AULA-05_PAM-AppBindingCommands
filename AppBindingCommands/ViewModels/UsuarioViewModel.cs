using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;
using System.Windows.Input;

namespace AppBindingCommands.ViewModels
{
    public class UsuarioViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        
        void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

           
        }
        private string name = string.Empty;
        private string displayMessege;

        public string DisplayName => $"Nome digitado : {Name}";

        public string Name
        {
            get => name;
            set
            {
                if (name == null)
                {
                    return;

                    name = value;
                    OnPropertyChanged(nameof(Name));
                    OnPropertyChanged(nameof(DisplayName));
                }
            }
        }
        public string DisplayMessege
        {
            get => displayMessege;
            set
            {
                if ( displayMessege == null)
                    
                   return;

                displayMessege = value;
                OnPropertyChanged(nameof(DisplayMessege));
            }
        }
    

        public ICommand ShowMessageCommand { get; }
        public ICommand CountCommand { get; }


        public void ShowMessage()
        {
            DateTime data = Preferences.Get("dtAtual", DateTime.MinValue);
            displayMessege = $"boa noite {Name}, Hoje é {data}";

        }


        public UsuarioViewModel()
        {
            ShowMessageCommand = new Command(ShowMessage);
            CountCommand = new Command(async () => await CountCharacters());

        }
        public async Task CountCharacters()
        {
            string nameLenght =
                string.Format("Seu nome tem {0}", name.Length);

            await Application.Current
                .MainPage.DisplayAlert("Informação", nameLenght, "Ok");

        }

        public async  Task CleanConfirmation()
        {
            if (await Application.Current.MainPage)
            {
                
            }
        }
    }
}
