using System.Collections.ObjectModel;
using System.Windows.Input;
using ArenaSportMaui.Models;
using ArenaSportMaui.Services;

namespace ArenaSportMaui.ViewModels
{
    public class FormularioReservaViewModel : BaseViewModel, IQueryAttributable
    {
        private readonly DatabaseService _dbService;
        private int _reservaId = 0; 

        public ObservableCollection<Cancha> Canchas { get; } = new();
        public ObservableCollection<ClienteSocio> Clientes { get; } = new();
        public ObservableCollection<EncargadoTurno> Encargados { get; } = new();
        public List<string> EstadosDisponibles { get; } = new() { "Pendiente", "Confirmada", "Cancelada" };

        private string _tituloPagina = "Nueva Reserva";
        public string TituloPagina
        {
            get => _tituloPagina;
            set => SetProperty(ref _tituloPagina, value);
        }

        private Cancha? _canchaSeleccionada;
        public Cancha? CanchaSeleccionada
        {
            get => _canchaSeleccionada;
            set
            {
                if (SetProperty(ref _canchaSeleccionada, value))
                    RecalcularTotal();
            }
        }

        private ClienteSocio? _clienteSeleccionado;
        public ClienteSocio? ClienteSeleccionado
        {
            get => _clienteSeleccionado;
            set => SetProperty(ref _clienteSeleccionado, value);
        }

        private EncargadoTurno? _encargadoSeleccionado;
        public EncargadoTurno? EncargadoSeleccionado
        {
            get => _encargadoSeleccionado;
            set => SetProperty(ref _encargadoSeleccionado, value);
        }

        private DateTime _fechaReserva = DateTime.Today;
        public DateTime FechaReserva
        {
            get => _fechaReserva;
            set => SetProperty(ref _fechaReserva, value);
        }

        private int _horas = 1;
        public int Horas
        {
            get => _horas;
            set
            {
                if (SetProperty(ref _horas, value))
                    RecalcularTotal();
            }
        }

        private double _totalPagar;
        public double TotalPagar
        {
            get => _totalPagar;
            set => SetProperty(ref _totalPagar, value);
        }

        private bool _incluyeBalon;
        public bool IncluyeBalon
        {
            get => _incluyeBalon;
            set => SetProperty(ref _incluyeBalon, value);
        }

        private string _estado = "Pendiente";
        public string Estado
        {
            get => _estado;
            set => SetProperty(ref _estado, value);
        }

        public ICommand GuardarCommand { get; }
        public ICommand CancelarCommand { get; }

        public FormularioReservaViewModel(DatabaseService dbService)
        {
            _dbService = dbService;
            GuardarCommand = new Command(async () => await GuardarAsync());
            CancelarCommand = new Command(async () => await CancelarAsync());
        }

        private ReservaCancha? _reservaRecibida;

       
        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("ReservaEditar", out var obj) && obj is ReservaCancha reserva)
            {
                _reservaRecibida = reserva;
                _reservaId = reserva.Id;
                TituloPagina = $"Editar Reserva #{reserva.Id}";
                FechaReserva = reserva.FechaReserva;
                Horas = reserva.Horas;
                TotalPagar = reserva.TotalPagar;
                IncluyeBalon = reserva.IncluyeBalon;
                Estado = reserva.Estado;
            }
        }

        public async Task CargarCatalogosAsync()
        {
            if (IsBusy) return;
            IsBusy = true;

            try
            {
                var listaCanchas = await _dbService.ObtenerCanchasAsync();
                var listaClientes = await _dbService.ObtenerClientesAsync();
                var listaEncargados = await _dbService.ObtenerEncargadosAsync();

                Canchas.Clear();
                foreach (var c in listaCanchas) Canchas.Add(c);

                Clientes.Clear();
                foreach (var cl in listaClientes) Clientes.Add(cl);

                Encargados.Clear();
                foreach (var e in listaEncargados) Encargados.Add(e);

               
                if (_reservaRecibida != null)
                {
                    CanchaSeleccionada = Canchas.FirstOrDefault(c => c.Id == _reservaRecibida.CanchaId);
                    ClienteSeleccionado = Clientes.FirstOrDefault(c => c.Id == _reservaRecibida.ClienteSocioId);
                    EncargadoSeleccionado = Encargados.FirstOrDefault(e => e.Id == _reservaRecibida.EncargadoTurnoId);
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Error al cargar catálogos: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void RecalcularTotal()
        {
            TotalPagar = (CanchaSeleccionada != null && Horas > 0)
                ? CanchaSeleccionada.ValorHora * Horas
                : 0;
        }

        private async Task GuardarAsync()
        {
        
            if (CanchaSeleccionada == null || ClienteSeleccionado == null || EncargadoSeleccionado == null)
            {
                await Shell.Current.DisplayAlert("Datos Incompletos", "Seleccione una cancha, un cliente y un encargado.", "OK");
                return;
            }

            if (Horas <= 0 || Horas > 12)
            {
                await Shell.Current.DisplayAlert("Horas Inválidas", "Las horas deben estar entre 1 y 12.", "OK");
                return;
            }

            IsBusy = true;
            try
            {
                var reserva = new ReservaCancha
                {
                    Id = _reservaId, 
                    CanchaId = CanchaSeleccionada.Id,
                    ClienteSocioId = ClienteSeleccionado.Id,
                    EncargadoTurnoId = EncargadoSeleccionado.Id,
                    FechaReserva = FechaReserva,
                    Horas = Horas,
                    TotalPagar = TotalPagar,
                    IncluyeBalon = IncluyeBalon,
                    Estado = string.IsNullOrWhiteSpace(Estado) ? "Pendiente" : Estado
                };

                await _dbService.GuardarReservaAsync(reserva);
                await Shell.Current.DisplayAlert("Éxito", "Reserva guardada correctamente.", "OK");
                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"No se pudo guardar: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task CancelarAsync()
        {
            bool salir = await Shell.Current.DisplayAlert("Cancelar", "¿Descartar cambios y volver?", "Sí", "No");
            if (salir)
                await Shell.Current.GoToAsync("..");
        }
    }
}