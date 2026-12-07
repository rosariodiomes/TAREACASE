using TareacaseApp.Connection;
using TareacaseApp.Repository;
using TareacaseApp.Screens;
using TareacaseApp.Services;

var databasePath = Path.Combine(AppContext.BaseDirectory, "Database", "tareacase.db");
Directory.CreateDirectory(Path.GetDirectoryName(databasePath)!);
var db = new Database(databasePath);
db.Initialize();
var tareaRepository = new TareaRepository(db);
var tareaService = new TareaService(tareaRepository);

var screen = new MainScreen(tareaService);
screen.ShowUI();