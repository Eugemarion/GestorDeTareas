using System.Threading;
using GestorDeTareas;

TareaRepository repo = new TareaRepository();

bool continuar = true;

while (continuar)
{
    Console.WriteLine("=== GESTOR DE TAREAS ===");
    Console.WriteLine("1. Crear tarea");
    Console.WriteLine("2. Listar tareas");
    Console.WriteLine("3. Cambiar estado");
    Console.WriteLine("4. Ver tareas vencidas");
    Console.WriteLine("5. Salir");
    Console.Write("Opción: ");

    string opcion = Console.ReadLine();
    Console.WriteLine();

    switch (opcion)
    {
        case "1":
            CrearTarea(repo);
            break;
        case "2":
            ListarTareas(repo);
            break;
        case "3":
            CambiarEstado(repo);
            break;
        case "4":
            MostrarVencidas(repo);
            break;
        case "5":
            continuar = false;
           
            break;
        default:
            Console.WriteLine("Opción inválida.");
            break;
    }

    Console.WriteLine();
}

void CrearTarea(TareaRepository repo)
{
    Console.Write("Título: ");
    string titulo = Console.ReadLine();

    Console.Write("Descripción: ");
    string descripcion = Console.ReadLine();

    Console.WriteLine("Prioridad: 0=Baja, 1=Media, 2=Alta");
    Console.Write("Elegí prioridad: ");
    string prioTxt = Console.ReadLine();

    Prioridad prioridad = Prioridad.Media;
    if (int.TryParse(prioTxt, out int pr) && pr >= 0 && pr <= 2)
        prioridad = (Prioridad)pr;

    Console.Write("Fecha límite (YYYY-MM-DD) o Enter para omitir: ");
    string fechaTxt = Console.ReadLine();

    DateTime? fechaLimite = null;
    if (!string.IsNullOrWhiteSpace(fechaTxt) && DateTime.TryParse(fechaTxt, out DateTime fecha))
        fechaLimite = fecha;

    Tarea nueva = new Tarea
    {
        
        Titulo = titulo ?? "",
        Descripcion = descripcion ?? "",
        Prioridad = prioridad,
        FechaLimite = fechaLimite
    };

    repo.Agregar(nueva);
    Console.WriteLine("Tarea creada.");
}

void ListarTareas(TareaRepository repo)
{
    var tareas = repo.ObtenerTodas()
       .OrderBy(t => t.Estado)
       .ThenByDescending(t => t.Prioridad)
       .ToList();

    if (tareas.Count == 0)
    {
        Console.WriteLine("No hay tareas.");
        return;
    }

    foreach (var t in tareas)
    {
        Console.WriteLine($"[{t.Id}] {t.Titulo} | {t.Estado} | {t.Prioridad} | Límite: {(t.FechaLimite?.ToString("yyyy-MM-dd") ?? "-")}");
    }
}

void CambiarEstado(TareaRepository repo)
{
    Console.Write("ID de la tarea: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("ID inválido.");
        return;
    }

    Console.WriteLine("Nuevo estado:");
    Console.WriteLine("0 = Pendiente");
    Console.WriteLine("1 = En Progreso");
    Console.WriteLine("2 = Completada");
    Console.Write("Elegí: ");

    if (!int.TryParse(Console.ReadLine(), out int est) || est < 0 || est > 2)
    {
        Console.WriteLine("Estado inválido.");
        return;
    }

    bool ok = repo.CambiarEstado(id, (EstadoTarea)est);
    Console.WriteLine(ok ? "Estado actualizado." : "No se encontró la tarea.");
}

void MostrarVencidas(TareaRepository repo)
{
    var vencidas = repo.ObtenerTodas()
        .Where(t => t.FechaLimite.HasValue
                    && t.FechaLimite.Value < DateTime.Now
                    && t.Estado != EstadoTarea.Completada)
        .ToList();

    if (vencidas.Count == 0)
    {
        Console.WriteLine("No hay tareas vencidas");
        return;
    }

    Console.WriteLine("Tareas vencidas:");
    foreach (var t in vencidas)
    {
        Console.WriteLine($"[{t.Id}] {t.Titulo} | Límite: {t.FechaLimite:yyyy-MM-dd}");
    }
}