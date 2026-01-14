using System.Collections.Generic;

namespace GestorDeTareas
{
    public class TareaRepository
    {
        private List<Tarea> _tareas = new List<Tarea>();
        private int _ultimoId = 0;

        public void Agregar(Tarea tarea)
        {
            _ultimoId++;
            tarea.Id = _ultimoId;
            _tareas.Add(tarea);
        }

        public List<Tarea> ObtenerTodas()
        {
            return _tareas;
        }

        public bool CambiarEstado(int id, EstadoTarea nuevoEstado)
        {
            var tarea = _tareas.FirstOrDefault(t => t.Id == id);
            if (tarea == null) return false;

            tarea.Estado = nuevoEstado;
            return true;
        }
    }
}
