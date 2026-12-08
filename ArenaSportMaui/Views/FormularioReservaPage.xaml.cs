using ArenaSportMaui.ViewModels;

namespace ArenaSportMaui.Views
{
    public partial class FormularioReservaPage : ContentPage
    {
        private readonly FormularioReservaViewModel _vm;

        public FormularioReservaPage(FormularioReservaViewModel vm)
        {
            InitializeComponent();
            _vm = vm;
            BindingContext = _vm;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _vm.CargarCatalogosAsync();
        }
    }
}