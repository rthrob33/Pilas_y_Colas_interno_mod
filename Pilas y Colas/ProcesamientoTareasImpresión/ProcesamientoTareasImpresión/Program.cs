using ProcesamientoTareasImpresión.Queue;

internal class Program
{
    static void Main(string[] args)
    {
        LinkedQueue<Impresion> cola = new LinkedQueue<Impresion>();

        
        cola.Enqueue(new Impresion { NombreArchivo = "Reporte1.pdf", Paginas = 10, Usuario = "Edison" });
        cola.Enqueue(new Impresion { NombreArchivo = "Factura2025.docx", Paginas = 2, Usuario = "Daniela" });
        cola.Enqueue(new Impresion { NombreArchivo = "Imagen.png", Paginas = 1, Usuario = "Luis" });
        cola.Enqueue(new Impresion { NombreArchivo = "Contrato.docx", Paginas = 5, Usuario = "María" });
        cola.Enqueue(new Impresion { NombreArchivo = "Resumen.xlsx", Paginas = 3, Usuario = "Carlos" });

       
        Console.WriteLine("Procesando impresión:");
        Console.WriteLine("Impreso: " + cola.Dequeue());
        Console.WriteLine("Impreso: " + cola.Dequeue());
        Console.WriteLine("Impreso: " + cola.Dequeue());


        Console.WriteLine($"\nArchivos pendientes: {cola.Count()}");


        Console.WriteLine("Siguiente archivo en cola:");
        Console.WriteLine(cola.Peek());
    }
}