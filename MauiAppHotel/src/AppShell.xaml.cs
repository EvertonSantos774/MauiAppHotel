namespace MauiAppHotel
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            
            Routing.RegisterRoute("SobrePage", typeof(Views.Sobre));
            Routing.RegisterRoute(nameof(Views.ContratacaoHospedagem), typeof(Views.ContratacaoHospedagem));
        }
    }
}
