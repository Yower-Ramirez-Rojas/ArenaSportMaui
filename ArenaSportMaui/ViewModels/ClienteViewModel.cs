using System.Collections.ObjectModel;
using System.Windows.Input;
using ArenaSportMaui.Models;
using ArenaSportMaui.Services;

namespace ArenaSportMaui.ViewModels
{
    public class ClientesViewModel : BaseViewModel
    {
        private readonly DatabaseService _dbService;

        public ObservableCollection<ClienteSocio> Clientes { get; } = new();

        private string _nombreCompleto = string.Empty;
        public string NombreCompleto
        {
            get => _nombreCompleto;
            set => SetProperty(ref _nombreCompleto, value);
        }

        private string _telefono = string.Empty;
        public string Telefono
        {
            get => _telefono;
            set => SetProperty(ref _telefono, value);
        }

        private bool _esSocioFrecuente;
        public bool EsSocioFrecuente
        {
            get => _esSocioFrecuente;
            set => SetProperty(ref _esSocioFrecuente, value);
        }

        public ICommand AgregarClienteCommand { get; }

        public ClientesViewModel(DatabaseService dbService)
        {
            _dbService = dbService;
            AgregarClienteCommand = new Command(async () => await AgregarClienteAsync());
        }

        public async Task CargarAsync()
        {
            if (IsBusy) return;
            IsBusy = true;

            try
            {
                var lista = await _dbService.ObtenerClientesAsync();
                Clientes.Clear();
                foreach (var item in lista)
                    Clientes.Add(item);
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Error al cargar socios: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task AgregarClienteAsync()
        {
            if (string.IsNullOrWhiteSpace(NombreCompleto) || string.IsNullOrWhiteSpace(Telefono))
            {
                await Shell.Current.DisplayAlert("Validación", "Ingrese el nombre y teléfono del socio.", "OK");
                return;
            }

            try
            {
                var nuevo = new ClienteSocio
                {
                    NombreCompleto = NombreCompleto.Trim(),
                    Telefono = Telefono.Trim(),
                    EsSocioFrecuente = EsSocioFrecuente
                };

                await _dbService.GuardarClienteAsync(nuevo);
                Clientes.Add(nuevo);

            
                NombreCompleto = string.Empty;
                Telefono = string.Empty;
                EsSocioFrecuente = false;

                await Shell.Current.DisplayAlert("Listo", "Socio registrado en la base de datos.", "OK");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"No se pudo registrar: {ex.Message}", "OK");
            }
        }
    }
}