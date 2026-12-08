using ArenaSportMaui.Views;

namespace ArenaSportMaui
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("ReservasPage", typeof(ReservasPage));
            Routing.RegisterRoute("FormularioReservaPage", typeof(FormularioReservaPage));
            Routing.RegisterRoute("ClientesPage", typeof(ClientesPage));
        }
    }
}