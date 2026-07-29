using Caracteristicas;
using System.Runtime.InteropServices;
using System.Text.Json;

HttpClient cliente = new HttpClient();
HttpResponseMessage respuesta = await cliente.GetAsync("https://jsonplaceholder.typicode.com/users/");
respuesta.EnsureSuccessStatusCode();

string cuerpoRespuesta = await respuesta.Content.ReadAsStringAsync();
List<Usuario> listaUsuarios = JsonSerializer.Deserialize<List<Usuario>>(cuerpoRespuesta);

foreach (Usuario item in listaUsuarios.Take(5))
{
    Console.WriteLine($"\nNombre: {item.name} | Correo electrónico: {item.email} | Dirección: {item.address.street} {item.address.suite} - {item.address.city}");
}

