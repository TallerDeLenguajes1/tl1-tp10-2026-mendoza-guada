using System.Text.Json;

HttpClient cliente = new HttpClient();
HttpResponseMessage respuesta = await cliente.GetAsync("https://jsonplaceholder.typicode.com/todos/");
respuesta.EnsureSuccessStatusCode();

string cuerpoRespuesta = await respuesta.Content.ReadAsStringAsync();
List<Tarea> listaTarea = JsonSerializer.Deserialize<List<Tarea>>(cuerpoRespuesta);
List<Tarea> completadas = new List<Tarea>();
List<Tarea> pendientes = new List<Tarea>();

foreach (Tarea item in listaTarea)
{
    if (item.completed==false)
    {pendientes.Add(item);
    }else{
        completadas.Add(item);
    } 
}

Console.WriteLine("\n\n---TAREAS PENDIENTES---\n");

foreach (Tarea item in pendientes)
{
    Console.WriteLine($"TAREA id {item.id} | Título: {item.title} | Completada: {item.completed}\n");
}
Console.WriteLine("\n\n---TAREAS COMPLETADAS---\n");

foreach (Tarea item in completadas)
{
    Console.WriteLine($"TAREA id {item.id} | Título: {item.title} | Completada: {item.completed}\n");
}

var opciones = new JsonSerializerOptions
        {
            WriteIndented = true,            
            PropertyNameCaseInsensitive = true
        };
string archivoSalida=JsonSerializer.Serialize(listaTarea, opciones);
File.WriteAllText("tareas.json", archivoSalida);
