using System;

namespace Domain
{



    public class IM253E09Prestamo
    {



        public Guid Id { get; set; }




        public Guid UsuarioId { get; set; }




        public Guid LibroId { get; set; }




        public DateTime FechaPrestamo { get; set; }




        public DateTime? FechaDevolucion { get; set; }




        public IM253E09Usuario? Usuario { get; set; }




        public IM253E09Libro? Libro { get; set; }
    }
}
