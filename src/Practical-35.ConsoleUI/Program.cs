// Resolves to src/Practical-35.ConsoleUI/logs/app.txt regardless of where the app is launched from.
var logPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "logs", "app.txt"));

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices(services =>
    {
        services.AddAutoMapper(cfg => cfg.AddMaps(typeof(StudentMappingProfile).Assembly));
        services.AddValidatorsFromAssemblyContaining<CreateStudentDtoValidator>();
        services.AddScoped<IStudentRepository, InMemoryStudentRepository>();
        services.AddScoped<IStudentService, StudentService>();
        services.AddScoped<MainMenu>();
    })
    .ConfigureLogging(logging =>
    {
        logging.ClearProviders();
        logging.AddProvider(new FileLoggerProvider(logPath));
    })
    .Build();

using var scope = host.Services.CreateScope();
var menu = scope.ServiceProvider.GetRequiredService<MainMenu>();
menu.Run();
