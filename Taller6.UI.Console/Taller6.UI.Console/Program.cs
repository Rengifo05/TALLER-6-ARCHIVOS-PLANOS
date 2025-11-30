using Taller6.Core;

class Program
{
    static void Main()
    {
        var archivo = new ArchivoService();
        int opcion;

        do
        {
            Console.WriteLine(" ARCHIVOS PLANOS ");
            Console.WriteLine("1. Agregar persona");
            Console.WriteLine("2. Listar personas");
            Console.WriteLine("3. Buscar persona");
            Console.WriteLine("4. Actualizar persona");
            Console.WriteLine("5. Eliminar persona");
            Console.WriteLine("0. Salir");
            Console.Write("Digite una opción: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
                opcion = -1;

            Console.WriteLine();

            switch (opcion)
            {
                case 1:
                    Agregar(archivo);
                    break;
                case 2:
                    Listar(archivo);
                    break;
                case 3:
                    Buscar(archivo);
                    break;
                case 4:
                    Actualizar(archivo);
                    break;
                case 5:
                    Eliminar(archivo);
                    break;
            }

            Console.WriteLine();

        } while (opcion != 0);
    }

    static void Agregar(ArchivoService archivo)
    {
        Console.Write("Cédula: ");
        var ced = Console.ReadLine();

        Console.Write("Nombre: ");
        var nom = Console.ReadLine();

        Console.Write("Edad: ");
        var edad = int.Parse(Console.ReadLine());

        archivo.Agregar(new Persona { Cedula = ced, Nombre = nom, Edad = edad });

        Console.WriteLine("Persona registrada.");
    }

    static void Listar(ArchivoService archivo)
    {
        var lista = archivo.LeerTodo();
        foreach (var p in lista)
            Console.WriteLine($"{p.Cedula} - {p.Nombre} - {p.Edad}");
    }

    static void Buscar(ArchivoService archivo)
    {
        Console.Write("Cédula a buscar: ");
        var ced = Console.ReadLine();

        var p = archivo.Buscar(ced);
        if (p != null)
            Console.WriteLine($"{p.Cedula} - {p.Nombre} - {p.Edad}");
        else
            Console.WriteLine("Persona no encontrada.");
    }

    static void Actualizar(ArchivoService archivo)
    {
        Console.Write("Cédula de la persona a actualizar: ");
        var ced = Console.ReadLine();

        var p = archivo.Buscar(ced);
        if (p == null)
        {
            Console.WriteLine("No existe.");
            return;
        }

        Console.Write("Nuevo nombre: ");
        p.Nombre = Console.ReadLine();

        Console.Write("Nueva edad: ");
        p.Edad = int.Parse(Console.ReadLine());

        archivo.Actualizar(p);
        Console.WriteLine("Actualizado.");
    }

    static void Eliminar(ArchivoService archivo)
    {
        Console.Write("Cédula a eliminar: ");
        var ced = Console.ReadLine();

        archivo.Eliminar(ced);
        Console.WriteLine("Eliminado.");
    }
}
