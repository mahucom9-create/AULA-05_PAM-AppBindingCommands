using Microsoft.Extensions.DependencyInjection;

namespace AppBindingCommands
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            DateTime data = DateTime.Now;
            Preferences.Set("DataAtual", data);
            Preferences.Set("AcaoInicial", string.Format("* App executado às {0}", data));

            MainPage = new AppShell();

        }

        /*protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }*/
        protected override void OnStart()
        {
            base.OnStart();
            Preferences.Set("AcaoStart", string.Format("* App iniciado às {0}. \n", DateTime.Now));

        }
        protected override void OnSleep()
        {
            base.OnSleep();
            Preferences.Set("AcaoSLeep", string.Format("* App em segundo plano às {0}. \n", DateTime.Now));

        }
        protected override void OnResume()
        {
            base.OnResume();
            Preferences.Set("AcaoResume", string.Format("* App reativado às {0}. \n", DateTime.Now));
        }
    }

}