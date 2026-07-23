namespace SIGIP.Application.Common.Constants;

/// <summary>
/// Catálogo estático de permisos del sistema, agrupados por módulo. Se
/// almacenan como Claims tipo "permiso" sobre cada Rol (RoleClaims de Identity),
/// evitando una tabla adicional para algo que rara vez cambia de estructura.
/// Agregar un permiso nuevo es agregar una línea aquí — no requiere migración.
/// </summary>
public static class PermisosCatalogo
{
    public const string TipoClaim = "permiso";

    public static readonly IReadOnlyDictionary<string, string[]> PorModulo = new Dictionary<string, string[]>
    {
        ["Instituciones"] = new[] { "Instituciones.Ver", "Instituciones.Crear", "Instituciones.Editar", "Instituciones.Eliminar" },
        ["Sedes"] = new[] { "Sedes.Ver", "Sedes.Crear", "Sedes.Editar", "Sedes.Eliminar" },
        ["Areas"] = new[] { "Areas.Ver", "Areas.Crear", "Areas.Editar", "Areas.Eliminar" },
        ["Bienes"] = new[] { "Bienes.Ver", "Bienes.Crear", "Bienes.Editar", "Bienes.Eliminar" },
        ["Traslados"] = new[] { "Traslados.Ver", "Traslados.Solicitar", "Traslados.Aprobar" },
        ["Prestamos"] = new[] { "Prestamos.Ver", "Prestamos.Crear", "Prestamos.RegistrarDevolucion" },
        ["Bajas"] = new[] { "Bajas.Ver", "Bajas.Solicitar", "Bajas.Aprobar" },
        ["Levantamientos"] = new[] { "Levantamientos.Ver", "Levantamientos.Ejecutar" },
        ["Reportes"] = new[] { "Reportes.Generar" },
        ["PanelIA"] = new[] { "PanelIA.Usar" },
        ["Usuarios"] = new[] { "Usuarios.Ver", "Usuarios.Crear", "Usuarios.Editar", "Usuarios.Eliminar" },
        ["Roles"] = new[] { "Roles.Ver", "Roles.Crear", "Roles.Editar", "Roles.Eliminar" },
        ["Configuracion"] = new[] { "Configuracion.Ver", "Configuracion.Editar" },
    };

    public static IEnumerable<string> Todos() => PorModulo.SelectMany(m => m.Value);
}
