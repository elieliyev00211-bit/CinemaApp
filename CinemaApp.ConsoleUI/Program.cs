using System.Globalization;
using System.Text;
using CinemaApp.BLL;
using CinemaApp.BLL.Dtos;
using CinemaApp.BLL.Services;
using Spectre.Console;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

var storage = StorageType.File;

var movieService = new MovieService(storage);
var sessionService = new SessionService(storage);
var ticketService = new TicketService(storage);

while (true)
{
    AnsiConsole.Clear();
    AnsiConsole.Write(
        new FigletText("CINEMA APP")
            .Centered()
            .Color(Color.Gold1));

    var choice = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("[yellow]Əsas Menyu (oxlarla seçin və Enter basın):[/]")
            .PageSize(10)
            .AddChoices(
                "1. Filmlər (siyahı, əlavə, yenilə, sil, axtar)",
                "2. Seanslar (siyahı, əlavə, sil, bugünkü)",
                "3. Bilet kassası (oturacaq xəritəsi, satış, ləğv, biletlər)",
                "4. Hesabatlar (film üzrə gəlir, doluluq faizi)",
                "0. Çıxış"));

    if (choice.StartsWith("0.")) break;

    switch (choice[0])
    {
        case '1': MoviesMenu(movieService); break;
        case '2': SessionsMenu(sessionService, movieService); break;
        case '3': TicketsMenu(ticketService, sessionService, movieService); break;
        case '4': ReportsMenu(ticketService, sessionService, movieService); break;
    }
}

static void Pause()
{
    AnsiConsole.MarkupLine("\n[grey]Davam etmək üçün istənilən düyməni basın...[/]");
    Console.ReadKey(true);
}

static void PrintError(string msg) =>
    AnsiConsole.MarkupLine($"[bold red]Xəta:[/] [red]{Markup.Escape(msg)}[/]");

static void PrintSuccess(string msg) =>
    AnsiConsole.MarkupLine($"[bold green]Uğurlu:[/] [green]{Markup.Escape(msg)}[/]");

// ===================== 1. FİLMLƏR =====================
static void MoviesMenu(MovieService movieService)
{
    while (true)
    {
        AnsiConsole.Clear();
        var sub = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[cyan]--- Filmlər Menyusu ---[/]")
                .AddChoices(
                    "1. Bütün filmlər",
                    "2. Yeni film əlavə et",
                    "3. Filmi yenilə",
                    "4. Filmi sil",
                    "5. Ada görə axtar",
                    "0. Geri"));

        if (sub.StartsWith("0.")) return;

        try
        {
            switch (sub[0])
            {
                case '1':
                    PrintMoviesTable(movieService.GetAll());
                    Pause();
                    break;

                case '2':
                    string title = AnsiConsole.Ask<string>("Filmin adı:");
                    string genre = AnsiConsole.Ask<string>("Janr:");
                    int duration = AnsiConsole.Ask<int>("Müddət (dəqiqə):");
                    int age = AnsiConsole.Ask<int>("Yaş həddi (0, 6, 12, 16, 18):");

                    movieService.Add(new MovieDto
                    {
                        Title = title,
                        Genre = genre,
                        DurationMinutes = duration,
                        AgeLimit = age
                    });
                    PrintSuccess("Film əlavə olundu.");
                    Pause();
                    break;

                case '3':
                    PrintMoviesTable(movieService.GetAll());
                    int upId = AnsiConsole.Ask<int>("Yenilənəcək filmin Id-si:");
                    var existing = movieService.GetById(upId);
                    if (existing == null)
                    {
                        PrintError("Film tapılmadı.");
                        Pause();
                        break;
                    }

                    string newTitle = AnsiConsole.Ask("Yeni ad:", existing.Title);
                    string newGenre = AnsiConsole.Ask("Yeni janr:", existing.Genre);
                    int newDur = AnsiConsole.Ask("Yeni müddət (dəq):", existing.DurationMinutes);
                    int newAge = AnsiConsole.Ask("Yeni yaş həddi:", existing.AgeLimit);

                    movieService.Update(new MovieDto
                    {
                        Id = upId,
                        Title = newTitle,
                        Genre = newGenre,
                        DurationMinutes = newDur,
                        AgeLimit = newAge
                    });
                    PrintSuccess("Film yeniləndi.");
                    Pause();
                    break;

                case '4':
                    PrintMoviesTable(movieService.GetAll());
                    int delId = AnsiConsole.Ask<int>("Silinəcək filmin Id-si:");
                    movieService.Delete(delId);
                    PrintSuccess("Film silindi.");
                    Pause();
                    break;

                case '5':
                    string query = AnsiConsole.Ask<string>("Axtarış sözü:");
                    PrintMoviesTable(movieService.Search(query));
                    Pause();
                    break;
            }
        }
        catch (BusinessException ex)
        {
            PrintError(ex.Message);
            Pause();
        }
    }
}

static void PrintMoviesTable(List<MovieDto> movies)
{
    if (movies.Count == 0)
    {
        AnsiConsole.MarkupLine("[yellow]Siyahı boşdur.[/]");
        return;
    }

    var table = new Table().Border(TableBorder.Rounded).BorderColor(Color.Cyan1);
    table.AddColumn("[bold]Id[/]");
    table.AddColumn("[bold]Ad[/]");
    table.AddColumn("[bold]Janr[/]");
    table.AddColumn("[bold]Müddət[/]");
    table.AddColumn("[bold]Yaş həddi[/]");

    foreach (var m in movies)
    {
        table.AddRow(
            m.Id.ToString(),
            Markup.Escape(m.Title),
            Markup.Escape(m.Genre),
            $"{m.DurationMinutes} dəq",
            $"{m.AgeLimit}+");
    }

    AnsiConsole.Write(table);
}

// ===================== 2. SEANSLAR =====================
static void SessionsMenu(SessionService sessionService, MovieService movieService)
{
    while (true)
    {
        AnsiConsole.Clear();
        var sub = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[cyan]--- Seanslar Menyusu ---[/]")
                .AddChoices(
                    "1. Bütün seanslar",
                    "2. Yeni seans əlavə et",
                    "3. Seansı sil",
                    "4. Bugünkü seanslar",
                    "0. Geri"));

        if (sub.StartsWith("0.")) return;

        try
        {
            switch (sub[0])
            {
                case '1':
                    PrintSessionsTable(sessionService.GetAll(), movieService);
                    Pause();
                    break;

                case '2':
                    PrintMoviesTable(movieService.GetAll());
                    int movieId = AnsiConsole.Ask<int>("Filmin Id-si:");
                    int hall = AnsiConsole.Ask<int>("Zal (1-3):");
                    string dtStr = AnsiConsole.Ask<string>("Başlama vaxtı (yyyy-MM-dd HH:mm):");

                    if (!DateTime.TryParseExact(dtStr.Trim(), "yyyy-MM-dd HH:mm",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startTime))
                    {
                        PrintError("Tarix formatı yanlışdır (nümunə: 2026-12-25 19:30).");
                        Pause();
                        break;
                    }

                    decimal price = AnsiConsole.Ask<decimal>("Bilet qiyməti (AZN):");

                    sessionService.Add(new SessionDto
                    {
                        MovieId = movieId,
                        Hall = hall,
                        StartTime = startTime,
                        Price = price
                    });
                    PrintSuccess("Seans əlavə olundu.");
                    Pause();
                    break;

                case '3':
                    PrintSessionsTable(sessionService.GetAll(), movieService);
                    int delId = AnsiConsole.Ask<int>("Silinəcək seansın Id-si:");
                    sessionService.Delete(delId);
                    PrintSuccess("Seans silindi.");
                    Pause();
                    break;

                case '4':
                    PrintSessionsTable(sessionService.GetTodaySessions(), movieService);
                    Pause();
                    break;
            }
        }
        catch (BusinessException ex)
        {
            PrintError(ex.Message);
            Pause();
        }
    }
}

static void PrintSessionsTable(List<SessionDto> sessions, MovieService movieService)
{
    if (sessions.Count == 0)
    {
        AnsiConsole.MarkupLine("[yellow]Seans tapılmadı.[/]");
        return;
    }

    var table = new Table().Border(TableBorder.Rounded).BorderColor(Color.Green);
    table.AddColumn("[bold]Id[/]");
    table.AddColumn("[bold]Film[/]");
    table.AddColumn("[bold]Zal[/]");
    table.AddColumn("[bold]Başlama vaxtı[/]");
    table.AddColumn("[bold]Qiymət[/]");

    foreach (var s in sessions)
    {
        var movie = movieService.GetById(s.MovieId);
        string title = movie != null ? $"{movie.Title} ({movie.AgeLimit}+)" : $"Film #{s.MovieId}";
        table.AddRow(
            s.Id.ToString(),
            Markup.Escape(title),
            $"Zal {s.Hall}",
            s.StartTime.ToString("yyyy-MM-dd HH:mm"),
            $"{s.Price:0.00} AZN");
    }

    AnsiConsole.Write(table);
}

// ===================== 3. BİLET KASSASI =====================
static void TicketsMenu(TicketService ticketService, SessionService sessionService, MovieService movieService)
{
    while (true)
    {
        AnsiConsole.Clear();
        var sub = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[cyan]--- Bilet Kassası ---[/]")
                .AddChoices(
                    "1. Seansın oturacaq xəritəsi (5x8)",
                    "2. Bilet sat",
                    "3. Bileti ləğv et",
                    "4. Seans üzrə satılmış biletlər",
                    "0. Geri"));

        if (sub.StartsWith("0.")) return;

        try
        {
            switch (sub[0])
            {
                case '1':
                    PrintSessionsTable(sessionService.GetAll(), movieService);
                    int mapSessionId = AnsiConsole.Ask<int>("Seansın Id-si:");
                    PrintSeatMap(ticketService.GetSoldSeats(mapSessionId));
                    Pause();
                    break;

                case '2':
                    PrintSessionsTable(sessionService.GetAll(), movieService);
                    int sellSessionId = AnsiConsole.Ask<int>("Seansın Id-si:");
                    PrintSeatMap(ticketService.GetSoldSeats(sellSessionId));

                    int row = AnsiConsole.Ask<int>("Sıra (1-5):");
                    int seat = AnsiConsole.Ask<int>("Yer (1-8):");
                    string customer = AnsiConsole.Ask<string>("Müştərinin adı:");
                    int customerAge = AnsiConsole.Ask<int>("Müştərinin yaşı:");

                    var ticket = ticketService.Sell(new TicketDto
                    {
                        SessionId = sellSessionId,
                        Row = row,
                        Seat = seat,
                        CustomerName = customer,
                        CustomerAge = customerAge
                    });

                    PrintSuccess($"Bilet satıldı! Id={ticket.Id}, Sıra {ticket.Row}, Yer {ticket.Seat}, Qiymət: {ticket.Price:0.00} AZN");
                    Pause();
                    break;

                case '3':
                    int cancelId = AnsiConsole.Ask<int>("Ləğv ediləcək biletin Id-si:");
                    ticketService.Refund(cancelId);
                    PrintSuccess("Bilet ləğv edildi və yer boşaldıldı.");
                    Pause();
                    break;

                case '4':
                    PrintSessionsTable(sessionService.GetAll(), movieService);
                    int listSessionId = AnsiConsole.Ask<int>("Seansın Id-si:");
                    var tickets = ticketService.GetTicketsBySession(listSessionId);

                    if (tickets.Count == 0)
                    {
                        AnsiConsole.MarkupLine("[yellow]Bu seansa bilet satılmayıb.[/]");
                    }
                    else
                    {
                        var table = new Table().Border(TableBorder.Rounded).BorderColor(Color.Yellow);
                        table.AddColumn("[bold]Id[/]");
                        table.AddColumn("[bold]Sıra/Yer[/]");
                        table.AddColumn("[bold]Müştəri[/]");
                        table.AddColumn("[bold]Qiymət[/]");
                        table.AddColumn("[bold]Satış vaxtı[/]");

                        foreach (var t in tickets)
                        {
                            table.AddRow(
                                t.Id.ToString(),
                                $"Sıra {t.Row}, Yer {t.Seat}",
                                Markup.Escape(t.CustomerName),
                                $"{t.Price:0.00} AZN",
                                t.SoldAt.ToString("yyyy-MM-dd HH:mm"));
                        }
                        AnsiConsole.Write(table);
                    }
                    Pause();
                    break;
            }
        }
        catch (BusinessException ex)
        {
            PrintError(ex.Message);
            Pause();
        }
    }
}

static void PrintSeatMap(List<(int Row, int Seat)> soldSeats)
{
    var taken = soldSeats.ToHashSet();
    var panel = new StringBuilder();
    panel.AppendLine("         [bold cyan]=== EKRAN ===[/]");
    panel.AppendLine("      1   2   3   4   5   6   7   8");

    for (int r = 1; r <= 5; r++)
    {
        panel.Append($"S{r}: ");
        for (int s = 1; s <= 8; s++)
        {
            panel.Append(taken.Contains((r, s)) ? "[red][[X]][/] " : "[green][[ ]][/] ");
        }
        panel.AppendLine();
    }
    panel.AppendLine("\n[green][[ ]][/] Boş   [red][[X]][/] Satılıb");

    AnsiConsole.Write(new Panel(panel.ToString())
        .Header("[yellow]Oturacaq Xəritəsi (5x8)[/]")
        .Border(BoxBorder.Rounded));
}

// ===================== 4. HESABATLAR =====================
static void ReportsMenu(TicketService ticketService, SessionService sessionService, MovieService movieService)
{
    while (true)
    {
        AnsiConsole.Clear();
        var sub = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[cyan]--- Hesabatlar ---[/]")
                .AddChoices(
                    "1. Film üzrə bilet sayı və ümumi gəlir",
                    "2. Seansların doluluq faizi",
                    "0. Geri"));

        if (sub.StartsWith("0.")) return;

        if (sub[0] == '1')
        {
            var report = ticketService.GetMovieRevenueReport();

            var table = new Table().Border(TableBorder.Rounded).BorderColor(Color.Gold1);
            table.AddColumn("[bold]Film[/]");
            table.AddColumn("[bold]Satılmış bilet[/]");
            table.AddColumn("[bold]Ümumi gəlir[/]");

            var chart = new BarChart()
                .Width(60)
                .Label("[bold yellow]Filmlər üzrə gəlir (AZN)[/]")
                .CenterLabel();

            decimal totalAll = 0;
            int countAll = 0;

            foreach (var item in report)
            {
                totalAll += item.Revenue;
                countAll += item.TicketCount;

                table.AddRow(Markup.Escape(item.MovieTitle), item.TicketCount.ToString(), $"{item.Revenue:0.00} AZN");
                if (item.Revenue > 0)
                    chart.AddItem(Markup.Escape(item.MovieTitle), (double)item.Revenue, Color.Gold1);
            }

            table.AddRow("[bold]CƏMİ[/]", $"[bold]{countAll}[/]", $"[bold green]{totalAll:0.00} AZN[/]");
            AnsiConsole.Write(table);
            AnsiConsole.WriteLine();
            AnsiConsole.Write(chart);
            Pause();
        }
        else if (sub[0] == '2')
        {
            var sessions = sessionService.GetAll();

            var table = new Table().Border(TableBorder.Rounded).BorderColor(Color.Cyan1);
            table.AddColumn("[bold]Seans Id[/]");
            table.AddColumn("[bold]Film[/]");
            table.AddColumn("[bold]Zal[/]");
            table.AddColumn("[bold]Vaxt[/]");
            table.AddColumn("[bold]Doluluq[/]");

            foreach (var s in sessions)
            {
                var movie = movieService.GetById(s.MovieId);
                string title = movie != null ? movie.Title : $"Film #{s.MovieId}";
                int sold = ticketService.GetSoldSeats(s.Id).Count;
                double percent = sold / 40.0 * 100.0;

                table.AddRow(
                    s.Id.ToString(),
                    Markup.Escape(title),
                    $"Zal {s.Hall}",
                    s.StartTime.ToString("yyyy-MM-dd HH:mm"),
                    $"{sold}/40 ({percent:0.0}%)");
            }

            AnsiConsole.Write(table);
            Pause();
        }
    }
}