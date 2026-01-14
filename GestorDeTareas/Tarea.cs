using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestorDeTareas
{
    public enum EstadoTarea
    {
        Pendiente,
        EnProgreso,
        Completada
    }

    public enum Prioridad
    {
        Baja,
        Media,
        Alta
    }

    public class Tarea
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = "";
        public string Descripcion { get; set; } = "";
        public Prioridad Prioridad { get; set; } = Prioridad.Media;
        public EstadoTarea Estado { get; set; } = EstadoTarea.Pendiente;
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public DateTime? FechaLimite { get; set; }
    }

    
}

