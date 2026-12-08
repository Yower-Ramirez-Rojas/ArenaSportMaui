using System.Collections.ObjectModel;
using System.Windows.Input;
using ArenaSportMaui.Models;
using ArenaSportMaui.Services;

namespace ArenaSportMaui.ViewModels
{
    public class ReservasViewModel : BaseViewModel
    {
        private readonly DatabaseService _dbService;
        private List<ReservaCancha> _todasLasReservas = new();

        public ObservableCollection<ReservaCancha> Reservas { get; } = new();

        
        private int _totalReservas;
        public int TotalReservas
        {
            get => _totalReservas;
            set => SetProperty(ref _totalReservas, value);
        }

        private double _ingresosTotales;
        public double IngresosTotales
        {
            get => _ingresosTotales;
            set => SetProperty(ref _ingresosTotales, value);
        }

        private double _promedioHoras;
        public double PromedioHoras
        {
            get => _promedioHoras;
            set => SetProperty(ref _promedioHoras, value);
        }

        
        private string _textoBusqueda = string.Empty;
        public string TextoBusqueda
        {
            get => _textoBusqueda;
            set
            {
                if (SetProperty(ref _textoBusqueda, value))
                    FiltrarReservas();
            }
        }

        
        public ICommand CargarCommand { get; }
        public ICommand IrANuevaReservaCommand { get; }
        public ICommand EditarReservaCommand { get; }
        public ICommand EliminarReservaCommand { get; }
        public ICommand IrAClientesCommand { get; }
        public ICommand IrAListadoCommand { get; }

        public ReservasViewModel(DatabaseService dbService)
        {
            _dbService = dbService;

            CargarCommand = new Command(async () => await CargarAsync());
            IrANuevaReservaCommand = new Command(async () => await Shell.Current.GoToAsync("FormularioReservaPage"));
            IrAClientesCommand = new Command(async () => await Shell.Current.GoToAsync("ClientesPage"));
            IrAListadoCommand = new Command(async () => await Shell.Current.GoToAsync("ReservasPage"));

            EditarReservaCommand = new Command<ReservaCancha>(async (reserva) => await IrAEditarAsync(reserva));
            EliminarReservaCommand = new Command<ReservaCancha>(async (reserva) => await EliminarAsync(reserva));
        }

        public async Task CargarAsync()
        {
            if (IsBusy) return;
            IsBusy = true;

            try
            {
                _todasLasReservas = await _dbService.ObtenerReservasAsync();
                ActualizarMetricasLinq();
                FiltrarReservas();
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"No se pudieron cargar las reservas: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void ActualizarMetricasLinq()
        {
            TotalReservas = _todasLasReservas.Count;
            IngresosTotales = _todasLasReservas
                .Where(r => r.Estado != "Cancelada")
                .Sum(r => r.TotalPagar);
            PromedioHoras = _todasLasReservas.Any()
                ? Math.Round(_todasLasReservas.Average(r => r.Horas), 1)
                : 0;
        }

        private void FiltrarReservas()
        {
            var filtradas = string.IsNullOrWhiteSpace(TextoBusqueda)
                ? _todasLasReservas
                : _todasLasReservas.Where(r =>
                    r.NombreClienteTexto.Contains(TextoBusqueda, StringComparison.OrdinalIgnoreCase) ||
                    r.NombreCanchaTexto.Contains(TextoBusqueda, StringComparison.OrdinalIgnoreCase) ||
                    r.Estado.Contains(TextoBusqueda, StringComparison.OrdinalIgnoreCase)).ToList();

            Reservas.Clear();
            foreach (var item in filtradas)
                Reservas.Add(item);
        }

        private async Task IrAEditarAsync(ReservaCancha? reserva)
        {
            if (reserva == null) return;

            var parametros = new Dictionary<string, object>
            {
                { "ReservaEditar", reserva }
            };
            await Shell.Current.GoToAsync("FormularioReservaPage", parametros);
        }

        private async Task EliminarAsync(ReservaCancha? reserva)
        {
            if (reserva == null) return;

            bool confirmar = await Shell.Current.DisplayAlert(
                "Confirmar Eliminación",
                $"¿Desea eliminar la reserva de '{reserva.NombreClienteTexto}' en {reserva.NombreCanchaTexto}?",
                "Sí, Eliminar",
                "Cancelar");

            if (!confirmar) return;

            try
            {
                await _dbService.EliminarReservaAsync(reserva);
                _todasLasReservas.Remove(reserva);
                Reservas.Remove(reserva);
                ActualizarMetricasLinq();
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Error al eliminar: {ex.Message}", "OK");
            }
        }
    }
}