using ArenaSportMaui.ViewModels;

namespace ArenaSportMaui.Views
{
    public partial class DashboardPage : ContentPage
    {
        private readonly ReservasViewModel _vm;

        public DashboardPage(ReservasViewModel vm)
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