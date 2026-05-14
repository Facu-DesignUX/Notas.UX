using Spectre.Console;
using AppGestion.Application.Services;
using AppGestion.Infrastructure.Repositories;
using AppGestion.Domain.Models;
using AppGestion.Domain.Enums;

namespace AppGestion.ConsoleUI;

class Program
{
    static void Main(string[] args)
    {
        // Inicialización de la capa de Infraestructura y Aplicación
        var tareaRepo = new RepositorioJson<Tarea>("tareas.json");
        var agendaRepo = new RepositorioJson<NotaAgenda>("agenda.json");
        var gestionService = new GestionService(tareaRepo, agendaRepo);

        bool salir = false;

        while (!salir)
        {
            Console.Clear();
            
            // Título decorativo con Spectre.Console
            AnsiConsole.Write(
                new FigletText("Notas.UX")
                    .LeftJustified()
                    .Color(Color.Magenta1));

            AnsiConsole.MarkupLine("[red]F[/][darkorange]a[/][gold1]c[/][greenyellow]u[/][springgreen2]D[/][cyan1]e[/][deepskyblue1]v[/][dodgerblue1]-[/][blueviolet]U[/][magenta1]X[/] [bold white]V1.01[/]\n");

            // Menú interactivo
            var opcion = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("¿Qué deseas hacer?")
                    .PageSize(10)
                    .MoreChoicesText("[grey](Mueve las flechas hacia arriba y abajo)[/]")
                    .AddChoices(new[] {
                        "[cyan]![/] Ver Tareas",
                        "[yellow]+[/] Nueva Tarea",
                        "[green]@[/] Calendario",
                        "[magenta]*[/] Agenda / Notas Rápidas",
                        "[blue]?[/] Búsqueda Global",
                        "[red]X[/] Salir"
                    }));

            switch (opcion)
            {
                case "[cyan]![/] Ver Tareas":
                    VistaTareas(gestionService);
                    break;
                case "[yellow]+[/] Nueva Tarea":
                    VistaNuevaTarea(gestionService);
                    break;
                case "[green]@[/] Calendario":
                    VistaCalendario(gestionService);
                    break;
                case "[magenta]*[/] Agenda / Notas Rápidas":
                    VistaAgenda(gestionService);
                    break;
                case "[blue]?[/] Búsqueda Global":
                    VistaBusqueda(gestionService);
                    break;
                case "[red]X[/] Salir":
                    salir = true;
                    AnsiConsole.MarkupLine("[bold red]¡Hasta luego![/]");
                    break;
            }
        }
    }

    // --- MÉTODOS DE LAS VISTAS (Fase 4 - Por implementar) ---
    
    static void VistaTareas(GestionService service)
    {
        bool salirVista = false;
        while (!salirVista)
        {
            Console.Clear();
            AnsiConsole.Write(new Rule("[blue]Gestor de Tareas[/]").RuleStyle("grey").LeftJustified());

            var todasLasTareas = service.ObtenerTareas();

            if (!todasLasTareas.Any())
            {
                AnsiConsole.MarkupLine("\n[green]Aún no has creado ninguna tarea en el sistema.[/]\n");
                Pausa();
                return;
            }

            var filtro = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[white]¿Qué tareas deseas ver?[/]")
                    .AddChoices(new[] { "[yellow]Pendientes[/]", "[green]Completadas[/]", "[white]Todas[/]", "[grey]Volver al Menú Principal[/]" }));

            if (filtro == "[grey]Volver al Menú Principal[/]") return;

            var tareasFiltradas = todasLasTareas.Where(t => 
                filtro == "[white]Todas[/]" || 
                (filtro == "[yellow]Pendientes[/]" && !t.EstaCompletada) || 
                (filtro == "[green]Completadas[/]" && t.EstaCompletada)
            ).ToList();

            if (!tareasFiltradas.Any())
            {
                AnsiConsole.MarkupLine($"\n[yellow]No tienes tareas en la categoría '{filtro}'.[/]\n");
                Pausa();
                continue;
            }

            var agrupacion = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[white]¿Cómo deseas agrupar la vista?[/]")
                    .AddChoices(new[] { "Por Prioridad", "Por Etiqueta" }));

            Console.Clear();
            AnsiConsole.Write(new Rule($"[blue]Tareas {filtro} ({agrupacion})[/]").RuleStyle("grey").LeftJustified());

            if (agrupacion == "Por Prioridad")
            {
                var grupos = tareasFiltradas.GroupBy(t => t.Prioridad).OrderByDescending(g => g.Key);
                foreach (var grupo in grupos)
                {
                    string colorPrioridad = grupo.Key switch
                    {
                        Prioridad.Alta => "red",
                        Prioridad.Media => "yellow",
                        Prioridad.Baja => "green",
                        _ => "white"
                    };

                    AnsiConsole.MarkupLine($"\n[{colorPrioridad} bold]▶ Prioridad {grupo.Key}[/]");

                    foreach (var t in grupo)
                    {
                        string estadoStr = t.EstaCompletada ? "[green]V [/]" : "[yellow]... [/]";
                        string fechaStr = t.FechaObjetivo.HasValue ? t.FechaObjetivo.Value.ToString("dd/MM/yyyy") : "Sin fecha";
                        
                        var grid = new Grid()
                            .AddColumn(new GridColumn().NoWrap().PadRight(2))
                            .AddColumn(new GridColumn());
                            
                        grid.AddRow("[grey]Vencimiento:[/]", $"[white]{fechaStr}[/]");
                        grid.AddRow("[grey]Etiqueta:[/]", $"[cyan]{t.Etiqueta}[/]");
                        
                        if (!string.IsNullOrWhiteSpace(t.Descripcion))
                        {
                            grid.AddRow("[grey]Detalle:[/]", $"[white]{t.Descripcion}[/]");
                        }

                        var panel = new Panel(grid)
                            .Header($"{estadoStr}[bold {colorPrioridad}]{t.Titulo}[/]")
                            .BorderColor(Color.Grey)
                            .RoundedBorder()
                            .Padding(1, 1, 1, 0); // Un poco de aire adentro

                        AnsiConsole.Write(panel);
                    }
                }
            }
            else // Por Etiqueta
            {
                var grupos = tareasFiltradas.GroupBy(t => t.Etiqueta).OrderBy(g => g.Key);
                foreach (var grupo in grupos)
                {
                    AnsiConsole.MarkupLine($"\n[cyan bold]▶ Etiqueta: {grupo.Key}[/]");

                    foreach (var t in grupo)
                    {
                        string estadoStr = t.EstaCompletada ? "[green]V [/]" : "[yellow]... [/]";
                        string colorPrioridad = t.Prioridad switch
                        {
                            Prioridad.Alta => "red",
                            Prioridad.Media => "yellow",
                            Prioridad.Baja => "green",
                            _ => "white"
                        };

                        string fechaStr = t.FechaObjetivo.HasValue ? t.FechaObjetivo.Value.ToString("dd/MM/yyyy") : "Sin fecha";
                        
                        var grid = new Grid()
                            .AddColumn(new GridColumn().NoWrap().PadRight(2))
                            .AddColumn(new GridColumn());
                            
                        grid.AddRow("[grey]Vencimiento:[/]", $"[white]{fechaStr}[/]");
                        grid.AddRow("[grey]Prioridad:[/]", $"[{colorPrioridad}]{t.Prioridad}[/]");
                        
                        if (!string.IsNullOrWhiteSpace(t.Descripcion))
                        {
                            grid.AddRow("[grey]Detalle:[/]", $"[white]{t.Descripcion}[/]");
                        }

                        var panel = new Panel(grid)
                            .Header($"{estadoStr}[bold cyan]{t.Titulo}[/]")
                            .BorderColor(Color.Grey)
                            .RoundedBorder()
                            .Padding(1, 1, 1, 0);

                        AnsiConsole.Write(panel);
                    }
                }
            }

            // Opciones dinámicas de acción
            var opcionesAccion = new List<string>();
            if (tareasFiltradas.Any(t => !t.EstaCompletada))
            {
                opcionesAccion.Add("[green]Marcar como Completada[/]");
            }
            opcionesAccion.Add("[red]Eliminar Tarea[/]");
            opcionesAccion.Add("[grey]Volver al Filtro[/]");

            var accion = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("¿Qué deseas hacer con estas tareas?")
                    .AddChoices(opcionesAccion));

            if (accion == "[grey]Volver al Filtro[/]")
            {
                continue; // Vuelve arriba en el loop al selector de Filtro
            }
            else if (accion == "[green]Marcar como Completada[/]")
            {
                var pendientes = tareasFiltradas.Where(t => !t.EstaCompletada).ToList();
                var tareaACompletar = AnsiConsole.Prompt(
                    new SelectionPrompt<Tarea>()
                        .Title("[green]Selecciona la tarea que ya completaste:[/]")
                        .UseConverter(t => $"{t.Titulo} [grey]({t.Etiqueta})[/]")
                        .AddChoices(pendientes));

                tareaACompletar.EstaCompletada = true;
                service.ActualizarTarea(tareaACompletar);
                AnsiConsole.MarkupLine($"[bold green]¡Genial! La tarea '{tareaACompletar.Titulo}' fue marcada como lista.[/]");
                Thread.Sleep(1500);
            }
            else if (accion == "[red]Eliminar Tarea[/]")
            {
                var tareaAEliminar = AnsiConsole.Prompt(
                    new SelectionPrompt<Tarea>()
                        .Title("[red]Selecciona la tarea que deseas borrar definitivamente:[/]")
                        .UseConverter(t => $"{t.Titulo} [grey]({t.Etiqueta})[/]")
                        .AddChoices(tareasFiltradas));

                service.EliminarTarea(tareaAEliminar.Id);
                AnsiConsole.MarkupLine($"[bold red]Tarea '{tareaAEliminar.Titulo}' eliminada del sistema.[/]");
                Thread.Sleep(1500);
            }
        }
    }

    static void VistaCalendario(GestionService service)
    {
        Console.Clear();
        AnsiConsole.Write(new Rule("[green]Calendario de Tareas[/]").RuleStyle("grey").LeftJustified());

        var tareasConFecha = service.ObtenerTareas()
            .Where(t => t.FechaObjetivo.HasValue && !t.EstaCompletada)
            .OrderBy(t => t.FechaObjetivo.Value)
            .ToList();

        // Obtener el mes actual
        var hoy = DateTime.Today;
        
        var calendar = new Calendar(hoy.Year, hoy.Month);
        calendar.HeaderStyle(Style.Parse("blue bold"));
        calendar.AddCalendarEvent(hoy.Year, hoy.Month, hoy.Day); // Resaltar hoy
        calendar.HighlightStyle(Style.Parse("yellow bold")); // Hoy en amarillo

        // Agregar las tareas al calendario
        foreach (var t in tareasConFecha)
        {
            if (t.FechaObjetivo.Value.Year == hoy.Year && t.FechaObjetivo.Value.Month == hoy.Month)
            {
                // Solo si cae en este mes lo pintamos de rojo en el cuadrito
                // Spectre.Console permite un evento por día de forma nativa en su visualización simple
                calendar.AddCalendarEvent(t.FechaObjetivo.Value.Year, t.FechaObjetivo.Value.Month, t.FechaObjetivo.Value.Day);
            }
        }

        AnsiConsole.Write(calendar);
        AnsiConsole.WriteLine();

        if (tareasConFecha.Any())
        {
            AnsiConsole.MarkupLine("[bold white]Próximos Vencimientos:[/]");
            var tabla = new Table().Border(TableBorder.Minimal);
            tabla.AddColumn("Fecha");
            tabla.AddColumn("Prioridad");
            tabla.AddColumn("Título");

            foreach (var t in tareasConFecha.Take(10)) // Mostrar las 10 más próximas
            {
                string colorPrioridad = t.Prioridad switch
                {
                    Prioridad.Alta => "red",
                    Prioridad.Media => "yellow",
                    Prioridad.Baja => "green",
                    _ => "white"
                };

                bool estaVencida = t.FechaObjetivo.Value.Date < hoy;
                string fechaColor = estaVencida ? "red bold" : "white";

                tabla.AddRow(
                    $"[{fechaColor}]{t.FechaObjetivo.Value:dd/MM/yyyy}[/]", 
                    $"[{colorPrioridad}]{t.Prioridad}[/]", 
                    $"[white]{t.Titulo}[/]");
            }
            AnsiConsole.Write(tabla);
        }
        else
        {
            AnsiConsole.MarkupLine("[grey]No hay tareas pendientes con fecha asignada.[/]");
        }

        Pausa();
    }

    static void VistaNuevaTarea(GestionService service)
    {
        Console.Clear();
        AnsiConsole.Write(new Rule("[yellow]Nueva Tarea[/]").RuleStyle("grey").LeftJustified());

        var titulo = AnsiConsole.Ask<string>("[white]Título de la tarea (o escribe [yellow]'cancelar'[/] para volver):[/]");
        if (titulo.Trim().ToLower() == "cancelar") return;

        var descripcion = AnsiConsole.Ask<string>("[white]Detalle / Descripción:[/]");
        
        var tieneFecha = AnsiConsole.Confirm("[white]¿Deseas agregar una fecha objetivo?[/]");
        DateTime? fechaObjetivo = null;
        if (tieneFecha)
        {
            var fechaStr = AnsiConsole.Ask<string>("[white]Ingresa la fecha (formato DD/MM/AAAA):[/]");
            if (DateTime.TryParse(fechaStr, out DateTime dt))
            {
                fechaObjetivo = dt;
            }
            else
            {
                AnsiConsole.MarkupLine("[red]Formato inválido. Se guardará sin fecha.[/]");
            }
        }

        var prioridad = AnsiConsole.Prompt(
            new SelectionPrompt<Prioridad>()
                .Title("[white]Nivel de prioridad:[/]")
                .AddChoices(new[] { Prioridad.Alta, Prioridad.Media, Prioridad.Baja }));

        var etiqueta = AnsiConsole.Ask<string>("[white]Etiqueta o Categoría (ej. Personal, Trabajo):[/]");

        // Construir la nueva tarea
        var nuevaTarea = new Tarea
        {
            Titulo = titulo,
            Descripcion = descripcion,
            FechaObjetivo = fechaObjetivo,
            Prioridad = prioridad,
            Etiqueta = etiqueta,
            EstaCompletada = false
        };

        // Guardar usando el servicio funcional
        service.AgregarTarea(nuevaTarea);

        AnsiConsole.MarkupLine("\n[bold green]¡Tarea guardada exitosamente en el repositorio JSON![/]");
        Pausa();
    }

    static void VistaAgenda(GestionService service)
    {
        bool salirAgenda = false;
        while (!salirAgenda)
        {
            Console.Clear();
            AnsiConsole.Write(new Rule("[magenta]Agenda / Notas Rápidas[/]").RuleStyle("grey").LeftJustified());

            var notas = service.ObtenerNotasAgenda();

            if (!notas.Any())
            {
                AnsiConsole.MarkupLine("\n[grey]Tu agenda está vacía.[/]\n");
            }
            else
            {
                // Mostrar notas en paneles
                foreach (var nota in notas)
                {
                    var contenidoPanel = new Markup($"[white]{nota.Detalle}[/]\n\n[grey]Agregado el: {nota.FechaCreacion:dd/MM/yyyy HH:mm}[/]");
                    var panel = new Panel(contenidoPanel)
                        .Header($"[bold magenta]{nota.Titulo}[/]")
                        .BorderColor(Color.Magenta)
                        .RoundedBorder();
                        
                    AnsiConsole.Write(panel);
                }
            }

            // Submenú de la agenda
            var opcion = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("¿Qué deseas hacer en la Agenda?")
                    .AddChoices(new[] { "[green]Agregar Nota[/]", "[red]Eliminar Nota[/]", "[grey]Volver al Menú Principal[/]" }));

            if (opcion == "[grey]Volver al Menú Principal[/]")
            {
                salirAgenda = true;
            }
            else if (opcion == "[green]Agregar Nota[/]")
            {
                var titulo = AnsiConsole.Ask<string>("[white]Título de la nota (o escribe [yellow]'cancelar'[/] para volver):[/]");
                if (titulo.Trim().ToLower() == "cancelar") continue;

                var detalle = AnsiConsole.Ask<string>("[white]Detalle / Apuntes:[/]");

                var nuevaNota = new NotaAgenda
                {
                    Titulo = titulo,
                    Detalle = detalle
                };

                service.AgregarNotaAgenda(nuevaNota);
                AnsiConsole.MarkupLine("[bold green]¡Nota guardada![/]");
                Thread.Sleep(1000); // Pequeña pausa para que vea el mensaje antes de recargar
            }
            else if (opcion == "[red]Eliminar Nota[/]")
            {
                if (!notas.Any())
                {
                    AnsiConsole.MarkupLine("[yellow]No hay notas para eliminar.[/]");
                    Thread.Sleep(1000);
                    continue;
                }

                // Armar una lista de opciones con el título de la nota
                var notaAEliminar = AnsiConsole.Prompt(
                    new SelectionPrompt<NotaAgenda>()
                        .Title("[red]Selecciona la nota que deseas borrar:[/]")
                        .UseConverter(n => n.Titulo)
                        .AddChoices(notas));

                service.EliminarNotaAgenda(notaAEliminar.Id);
                AnsiConsole.MarkupLine($"[bold red]Nota '{notaAEliminar.Titulo}' eliminada.[/]");
                Thread.Sleep(1000);
            }
        }
    }

    static void VistaBusqueda(GestionService service)
    {
        Console.Clear();
        AnsiConsole.Write(new Rule("[cyan]Búsqueda Global[/]").RuleStyle("grey").LeftJustified());

        var textoBusqueda = AnsiConsole.Ask<string>("[white]Ingresa la palabra a buscar (título, descripción, etiqueta):[/]");
        
        // Ejecutamos nuestra búsqueda "fuzzy"
        var (tareas, notas) = service.BuscarGlobal(textoBusqueda);

        if (!tareas.Any() && !notas.Any())
        {
            AnsiConsole.MarkupLine($"\n[yellow]No se encontraron resultados para '[bold]{textoBusqueda}[/]'[/]");
            Pausa();
            return;
        }

        AnsiConsole.MarkupLine($"\n[green]¡Resultados encontrados para '[bold]{textoBusqueda}[/]'![/]\n");

        if (tareas.Any())
        {
            AnsiConsole.MarkupLine("[bold cyan]--- En Tareas ---[/]");
            var tabla = new Table().Border(TableBorder.Rounded);
            tabla.AddColumn("Tipo");
            tabla.AddColumn("Título");
            tabla.AddColumn("Detalle / Etiqueta");

            foreach (var t in tareas)
            {
                string estado = t.EstaCompletada ? "[green]Completada[/]" : "[yellow]Pendiente[/]";
                tabla.AddRow(estado, $"[white]{t.Titulo}[/]", $"[grey]{t.Descripcion}[/] / [cyan]{t.Etiqueta}[/]");
            }
            AnsiConsole.Write(tabla);
        }

        if (notas.Any())
        {
            AnsiConsole.WriteLine();
            AnsiConsole.MarkupLine("[bold magenta]--- En Agenda / Notas ---[/]");
            foreach (var n in notas)
            {
                var panel = new Panel($"[white]{n.Detalle}[/]")
                    .Header($"[magenta]{n.Titulo}[/]")
                    .Expand()
                    .RoundedBorder();
                AnsiConsole.Write(panel);
            }
        }

        Pausa();
    }

    static void Pausa()
    {
        AnsiConsole.MarkupLine("\n[grey]Presiona cualquier tecla para volver al menú principal...[/]");
        Console.ReadKey(true);
    }
}
