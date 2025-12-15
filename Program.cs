using System;

class Estudiante
{
    public int Id;
    public string Nombres;
    public string Apellidos;
    public string Direccion;
    public string[] Telefonos = new string[3];
}

class Program
{
    static void Main(string[] args)
    {
        Estudiante estudiante = new Estudiante();

        Console.WriteLine("=== REGISTRO DE ESTUDIANTE ===");

        Console.Write("Ingrese ID: ");
        estudiante.Id = int.Parse(Console.ReadLine());

        Console.Write("Ingrese nombres: ");
        estudiante.Nombres = Console.ReadLine();

        Console.Write("Ingrese apellidos: ");
        estudiante.Apellidos = Console.ReadLine();

        Console.Write("Ingrese dirección: ");
        estudiante.Direccion = Console.ReadLine();

        for (int i = 0; i < estudiante.Telefonos.Length; i++)
        {
            Console.Write($"Ingrese teléfono #{i + 1}: ");
            estudiante.Telefonos[i] = Console.ReadLine();
        }

        Console.WriteLine("\n=== DATOS REGISTRADOS ===");
        Console.WriteLine($"ID: {estudiante.Id}");
        Console.WriteLine($"Nombre completo: {estudiante.Nombres} {estudiante.Apellidos}");
        Console.WriteLine($"Dirección: {estudiante.Direccion}");

        Console.WriteLine("Teléfonos:");
        foreach (string telefono in estudiante.Telefonos)
        {
            Console.WriteLine(telefono);
        }
    }
}
