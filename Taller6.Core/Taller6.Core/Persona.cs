namespace Taller6.Core;

public class Persona
{
    public string Cedula { get; set; }
    public string Nombre { get; set; }
    public int Edad { get; set; }

    public override string ToString()
        => $"{Cedula};{Nombre};{Edad}";

    public static Persona FromString(string linea)
    {
        var partes = linea.Split(';');
        return new Persona
        {
            Cedula = partes[0],
            Nombre = partes[1],
            Edad = int.Parse(partes[2])
        };
    }
}
