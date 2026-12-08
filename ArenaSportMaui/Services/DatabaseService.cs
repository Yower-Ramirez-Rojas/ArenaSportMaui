using SQLite;
using ArenaSportMaui.Models;

namespace ArenaSportMaui.Services
{
    public class DatabaseService
    {
       
        private SQLiteAsyncConnection? _db;

       
        public async Task InicializarAsync()
        {
            if (_db != null) return;

            
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "arenasport.db3");
            _db = new SQLiteAsyncConnection(dbPath);

            
            await _db.CreateTableAsync<Cancha>();
            await _db.CreateTableAsync<EncargadoTurno>();
            await _db.CreateTableAsync<ClienteSocio>();
            await _db.CreateTableAsync<ReservaCancha>();

           
            if (await _db.Table<Cancha>().CountAsync() == 0)
            {
                await _db.InsertAllAsync(new List<Cancha>
                {
                    new Cancha { NombreCancha = "Cancha 1 - Fútbol 7 Techada", Superficie = "Pasto Sintético FIFA", ValorHora = 30000 },
                    new Cancha { NombreCancha = "Cancha 2 - Baby Fútbol", Superficie = "Carpeta Polideportiva", ValorHora = 22000 },
                    new Cancha { NombreCancha = "Cancha 3 - Pádel Panorámica", Superficie = "Césped Sintético Azul", ValorHora = 18000 }
                });
            }

            if (await _db.Table<EncargadoTurno>().CountAsync() == 0)
            {
                await _db.InsertAllAsync(new List<EncargadoTurno>
                {
                    new EncargadoTurno { NombreCompleto = "Diego Valdés", Turno = "Mañana", Telefono = "+56911112222" },
                    new EncargadoTurno { NombreCompleto = "Camila Fuentes", Turno = "Tarde", Telefono = "+56933334444" },
                    new EncargadoTurno { NombreCompleto = "Benjamín Rojas", Turno = "Noche", Telefono = "+56955556666" }
                });
            }

            if (await _db.Table<ClienteSocio>().CountAsync() == 0)
            {
                await _db.InsertAllAsync(new List<ClienteSocio>
                {
                    new ClienteSocio { NombreCompleto = "Joaquín Muñoz", Telefono = "+56988776655", EsSocioFrecuente = true },
                    new ClienteSocio { NombreCompleto = "Fernanda Silva", Telefono = "+56944332211", EsSocioFrecuente = false },
                    new ClienteSocio { NombreCompleto = "Matías Contreras", Telefono = "+56977665544", EsSocioFrecuente = true }
                });
            }

            if (await _db.Table<ReservaCancha>().CountAsync() == 0)
            {
                await _db.InsertAllAsync(new List<ReservaCancha>
                {
                    new ReservaCancha
                    {
                        CanchaId = 1,
                        ClienteSocioId = 1,
                        EncargadoTurnoId = 3,
                        FechaReserva = DateTime.Today,
                        Horas = 2,
                        TotalPagar = 60000,
                        IncluyeBalon = true,
                        Estado = "Confirmada"
                    },
                    new ReservaCancha
                    {
                        CanchaId = 3,
                        ClienteSocioId = 2,
                        EncargadoTurnoId = 2,
                        FechaReserva = DateTime.Today.AddDays(1),
                        Horas = 1,
                        TotalPagar = 18000,
                        IncluyeBalon = false,
                        Estado = "Pendiente"
                    }
                });
            }
        }

        
        public async Task<List<Cancha>> ObtenerCanchasAsync()
        {
            await InicializarAsync();
            return await _db!.Table<Cancha>().ToListAsync();
        }

        public async Task<List<EncargadoTurno>> ObtenerEncargadosAsync()
        {
            await InicializarAsync();
            return await _db!.Table<EncargadoTurno>().ToListAsync();
        }

        public async Task<List<ClienteSocio>> ObtenerClientesAsync()
        {
            await InicializarAsync();
            return await _db!.Table<ClienteSocio>().ToListAsync();
        }

        
        public async Task<int> GuardarClienteAsync(ClienteSocio cliente)
        {
            await InicializarAsync();
            return (cliente.Id != 0) ? await _db!.UpdateAsync(cliente) : await _db!.InsertAsync(cliente);
        }

        
        public async Task<List<ReservaCancha>> ObtenerReservasAsync()
        {
            await InicializarAsync();

            var canchas = await _db!.Table<Cancha>().ToListAsync();
            var clientes = await _db!.Table<ClienteSocio>().ToListAsync();
            var encargados = await _db!.Table<EncargadoTurno>().ToListAsync();
            var reservas = await _db!.Table<ReservaCancha>().OrderByDescending(r => r.FechaReserva).ToListAsync();

            
            foreach (var r in reservas)
            {
                r.NombreCanchaTexto = canchas.FirstOrDefault(c => c.Id == r.CanchaId)?.NombreCancha ?? "Cancha no asignada";
                r.NombreClienteTexto = clientes.FirstOrDefault(c => c.Id == r.ClienteSocioId)?.NombreCompleto ?? "Cliente no asignado";
                r.NombreEncargadoTexto = encargados.FirstOrDefault(e => e.Id == r.EncargadoTurnoId)?.NombreCompleto ?? "Sin encargado";
            }

            return reservas;
        }

       
        public async Task<int> GuardarReservaAsync(ReservaCancha reserva)
        {
            await InicializarAsync();
            return (reserva.Id != 0)
                ? await _db!.UpdateAsync(reserva)
                : await _db!.InsertAsync(reserva);
        }

        public async Task<int> EliminarReservaAsync(ReservaCancha reserva)
        {
            await InicializarAsync();
            return await _db!.DeleteAsync(reserva);
        }
    }
}