using ArenaSportMaui.ViewModels;

namespace ArenaSportMaui.Views
{
    public partial class ClientesPage : ContentPage
    {
        private readonly ClientesViewModel _vm;

        public ClientesPage(ClientesViewModel vm)
        {
            InitializeComponent();
            _vm = vm;
            BindingContext = _vm;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _vm.CargarAsync();
        }
    }
}