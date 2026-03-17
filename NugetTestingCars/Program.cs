using NugetCarsARG;

Console.WriteLine("Mis Coches");

try
{
    Garaje g = new Garaje();
    List<Coche> coches = g.GetCoches();
    
    if (coches == null || coches.Count == 0)
    {
        Console.WriteLine("No hay coches disponibles.");
    }
    else
    {
        foreach (Coche c in coches)
        {
            Console.WriteLine($"Id: {c.IdCoche} | Marca: {c.Marca} | Modelo: {c.Modelo} | Imagen: {c.Imagen}");
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Error al cargar los coches: {ex.Message}");
}

Console.WriteLine("Fin del Programa");
