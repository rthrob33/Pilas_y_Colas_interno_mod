namespace Sistema_de_Deshacer_Cambios_en_un_Editor.ActionNode
{
    public class Seccion
    {
        public string Nombre { get; set; } = "";
        public DateTime HoraIngreso { get; set; } = DateTime.Now;

        public override string ToString()
            => $"{Nombre} (Ingresó: {HoraIngreso:HH:mm:ss})";
    }
}
