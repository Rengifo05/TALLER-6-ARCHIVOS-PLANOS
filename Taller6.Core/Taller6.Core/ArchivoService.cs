using System.Text;

namespace Taller6.Core;

public class ArchivoService
{
    private readonly string _ruta = "personas.txt";

    public ArchivoService()
    {
        if (!File.Exists(_ruta))
            File.WriteAllText(_ruta, string.Empty);
    }

    public void Agregar(Persona persona)
    {
        File.AppendAllText(_ruta, persona + Environment.NewLine, Encoding.UTF8);
    }

    public List<Persona> LeerTodo()
    {
        var lista = new List<Persona>();
        foreach (var linea in File.ReadAllLines(_ruta))
        {
            if (!string.IsNullOrWhiteSpace(linea))
                lista.Add(Persona.FromString(linea));
        }
        return lista;
    }

    public Persona? Buscar(string cedula)
    {
        return LeerTodo().FirstOrDefault(p => p.Cedula == cedula);
    }

    public void Actualizar(Persona personaActualizada)
    {
        var personas = LeerTodo();
        for (int i = 0; i < personas.Count; i++)
        {
            if (personas[i].Cedula == personaActualizada.Cedula)
                personas[i] = personaActualizada;
        }
        GuardarTodos(personas);
    }

    public void Eliminar(string cedula)
    {
        var personas = LeerTodo();
        personas = personas.Where(p => p.Cedula != cedula).ToList();
        GuardarTodos(personas);
    }

    private void GuardarTodos(List<Persona> personas)
    {
        File.WriteAllLines(_ruta, personas.Select(p => p.ToString()), Encoding.UTF8);
    }
}
