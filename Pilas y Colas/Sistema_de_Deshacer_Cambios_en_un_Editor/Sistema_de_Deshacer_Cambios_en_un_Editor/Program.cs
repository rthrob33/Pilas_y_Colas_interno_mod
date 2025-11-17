using Navegación_Interna_con_Retroceso.ActionNode;
using Sistema_de_Deshacer_Cambios_en_un_Editor.ActionNode;

class Program
{
    static void Main()
    {
        LinkedStack<Seccion> historial = new LinkedStack<Seccion>();


        historial.Push(new Seccion { Nombre = "Inicio" });
        historial.Push(new Seccion { Nombre = "Configuración" });
        historial.Push(new Seccion { Nombre = "Reportes" });
        historial.Push(new Seccion { Nombre = "Perfil" });
        historial.Push(new Seccion { Nombre = "Estadísticas" });
        historial.Push(new Seccion { Nombre = "Notificaciones" });

        Console.WriteLine("Sección actual:");
        Console.WriteLine(historial.Peek());

        Console.WriteLine("\nRetroceso 1 (pop)");
        historial.Pop();
        Console.WriteLine("Nueva sección actual: " + historial.Peek());

        Console.WriteLine("\nRetroceso 2 (pop)");
        historial.Pop();
        Console.WriteLine("Nueva sección actual: " + historial.Peek());

        Console.WriteLine("\nRetroceso 3 (pop)");
        historial.Pop();
        Console.WriteLine("Nueva sección actual: " + historial.Peek());
        Console.WriteLine($"\nAcciones restantes: {historial.Count}");
    }
}