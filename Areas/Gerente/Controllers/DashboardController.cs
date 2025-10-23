using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Brose_OnboardingDashboard.Data;

namespace Brose_OnboardingDashboard.Areas.Gerente.Controllers
{
    /// <summary>
    /// Controlador del Dashboard de Gerente - Vista de áreas bajo su mando
    /// </summary>
    [Area("Gerente")]
    // [Authorize(Policy = "RequiereGerente")] // Deshabilitado temporalmente para desarrollo
    public class DashboardController : Controller
    {
        // private readonly ApplicationDbContext _context;

        // public DashboardController(ApplicationDbContext context)
        // {
        //     _context = context;
        // }

        /// <summary>
        /// Dashboard de Gerente con vista de áreas bajo su mando - VERSIÓN MOCK PARA PRUEBAS DE FRONTEND
        /// </summary>
        public IActionResult Index()
        {
            // DATOS MOCK - Sin conexión a base de datos
            
            // Información del gerente actual
            var gerenteInfo = new
            {
                Nombre = "María González",
                Puesto = "Gerente de Operaciones",
                Areas = new[] { "Producción", "Calidad", "Logística" },
                EmpleadosTotal = 24
            };

            // Empleados en proceso de onboarding por área
            var empleadosOnboardingPorArea = new List<dynamic>
            {
                new { 
                    Area = "Producción", 
                    EmpleadosOnboarding = 5, 
                    ProgresoPromedio = 65,
                    TareasPendientes = 12,
                    Empleados = new[]
                    {
                        new { Nombre = "Juan Pérez", FechaIngreso = "15/10/2025", Progreso = 70, Mentor = "Carlos Ruiz" },
                        new { Nombre = "Ana López", FechaIngreso = "20/10/2025", Progreso = 45, Mentor = "Laura Sánchez" },
                        new { Nombre = "Miguel Torres", FechaIngreso = "18/10/2025", Progreso = 80, Mentor = "Carlos Ruiz" }
                    }
                },
                new { 
                    Area = "Calidad", 
                    EmpleadosOnboarding = 3, 
                    ProgresoPromedio = 75,
                    TareasPendientes = 8,
                    Empleados = new[]
                    {
                        new { Nombre = "Sofia Martínez", FechaIngreso = "12/10/2025", Progreso = 85, Mentor = "Roberto Kim" },
                        new { Nombre = "Diego Herrera", FechaIngreso = "22/10/2025", Progreso = 60, Mentor = "Elena Vega" }
                    }
                },
                new { 
                    Area = "Logística", 
                    EmpleadosOnboarding = 2, 
                    ProgresoPromedio = 55,
                    TareasPendientes = 6,
                    Empleados = new[]
                    {
                        new { Nombre = "Carmen Jiménez", FechaIngreso = "19/10/2025", Progreso = 50, Mentor = "Pedro Morales" },
                        new { Nombre = "Ricardo Silva", FechaIngreso = "21/10/2025", Progreso = 60, Mentor = "Pedro Morales" }
                    }
                }
            };

            // Mentores disponibles en sus áreas
            var mentoresPorArea = new List<dynamic>
            {
                new { 
                    Area = "Producción", 
                    Mentores = new[]
                    {
                        new { 
                            Nombre = "Carlos Ruiz", 
                            NivelConocimientos = "Experto", 
                            CapacidadAplicacion = "Avanzada", 
                            ExpertoEnArea = true, 
                            CapacidadAsesoramiento = "Excelente",
                            EmpleadosAsignados = 2
                        },
                        new { 
                            Nombre = "Laura Sánchez", 
                            NivelConocimientos = "Avanzado", 
                            CapacidadAplicacion = "Buena", 
                            ExpertoEnArea = false, 
                            CapacidadAsesoramiento = "Buena",
                            EmpleadosAsignados = 1
                        }
                    }
                }
            };

            // KPIs del gerente
            var kpisGerente = new
            {
                EmpleadosOnboardingTotal = 10,
                ProgresoPromedioGeneral = 68,
                TareasPendientesTotal = 26,
                SatisfaccionPromedio = 4.3,
                RiesgoRotacionAlto = 1,
                RiesgoRotacionMedio = 3
            };

            ViewBag.GerenteInfo = gerenteInfo;
            ViewBag.EmpleadosOnboardingPorArea = empleadosOnboardingPorArea;
            ViewBag.MentoresPorArea = mentoresPorArea;
            ViewBag.KpisGerente = kpisGerente;

            return View();
        }

        /// <summary>
        /// Vista detallada de un área específica
        /// </summary>
        public IActionResult DetalleArea(string area)
        {
            // DATOS MOCK para área específica
            ViewBag.AreaSeleccionada = area;
            return View();
        }
    }
}