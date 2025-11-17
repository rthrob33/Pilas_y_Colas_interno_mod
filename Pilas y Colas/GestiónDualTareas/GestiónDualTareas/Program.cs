using GestiónDualTareas;
using GestiónDualTareas.Deque;

internal class Program
{
    static void Main(string[] args)
    {
        LinkedDeque<TaskItem> deque = new LinkedDeque<TaskItem>();

        Console.WriteLine("=== Insertando tareas ===");

        Insertar(deque, new TaskItem { Descripcion = "Responder correos", Prioridad = "Normal", Tiempo = 10 });
        Insertar(deque, new TaskItem { Descripcion = "Reunión urgente", Prioridad = "Alta", Tiempo = 30 });
        Insertar(deque, new TaskItem { Descripcion = "Revisión de reporte", Prioridad = "Normal", Tiempo = 20 });
        Insertar(deque, new TaskItem { Descripcion = "Falla en servidor", Prioridad = "Alta", Tiempo = 50 });
        Insertar(deque, new TaskItem { Descripcion = "Actualizar documentación", Prioridad = "Normal", Tiempo = 25 });
        Insertar(deque, new TaskItem { Descripcion = "Cliente molesto", Prioridad = "Alta", Tiempo = 40 });
        Insertar(deque, new TaskItem { Descripcion = "Organizar archivos", Prioridad = "Normal", Tiempo = 15 });
        Insertar(deque, new TaskItem { Descripcion = "Revisión de seguridad", Prioridad = "Alta", Tiempo = 60 });

        Console.WriteLine("\n=== Atendiendo tareas ===");

        Console.WriteLine($"Atendida: {deque.DeleteFront()}");
        Console.WriteLine($"Atendida: {deque.DeleteFront()}");
        Console.WriteLine($"Atendida: {deque.DeleteFront()}");

        Console.WriteLine("\n=== Tareas restantes ===");

        Node<TaskItem>? nodo = deque.GetFrontNode();
        int count = 0;

        while (nodo != null)
        {
            Console.WriteLine($" → {nodo.Value}");
            count++;
            nodo = nodo.Next;
        }

        Console.WriteLine($"\nTotal en espera: {count}");
    }

    static void Insertar(LinkedDeque<TaskItem> deque, TaskItem t)
    {
        if (t.Prioridad == "Alta")
        {
            deque.InsertFront(t);
            Console.WriteLine($"InsertFront: {t}");
        }
        else
        {
            deque.InsertRear(t);
            Console.WriteLine($"InsertRear: {t}");
        }
    }
}