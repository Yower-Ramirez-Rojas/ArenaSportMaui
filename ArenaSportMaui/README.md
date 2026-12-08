# ArenaSportMaui — Gestión de Club Deportivo y Canchas

Aplicación móvil multiplataforma desarrollada en **.NET MAUI (.NET 8/10)** bajo arquitectura **MVVM estricta** y persistencia relacional local en **SQLite** (`sqlite-net-pcl`), para la administración de reservas de canchas deportivas, socios, encargados de turno e indicadores operativos en tiempo real.

- **Asignatura:** Programación .NET (IEI-089) — Evaluación Final Unidad III
- **Institución:** Instituto Profesional Santo Tomás
- **Docente:** Leonardo Rodríguez
- **Autor:** Yower Ramírez Rojas

---

## 1. Arquitectura y Estructura del Proyecto (MVVM)

El proyecto respeta la separación estricta de responsabilidades con Code-Behind (`.xaml.cs`) libre de lógica de negocio o consultas a base de datos:

```text
ArenaSportMaui/
├── Models/          # Entidades POCO mapeadas a SQLite (4 tablas relacionales)
├── Services/        # DatabaseService.cs (CRUD asíncrono async/await y Seed Data)
├── ViewModels/      # BaseViewModel, ReservasViewModel, FormularioReservaViewModel, ClienteViewModel
├── Views/           # DashboardPage, ReservasPage, FormularioReservaPage, ClientesPage
└── MauiProgram.cs   # Contenedor nativo de Inyección de Dependencias (Singleton / Transient)