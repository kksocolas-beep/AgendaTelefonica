using System;

namespace AgendaTelefonica
{
    /// <summary>
    /// REGISTRO (struct) que agrupa los datos de un contacto.
    /// Los campos son privados (encapsulamiento) y solo se leen con propiedades.
    /// </summary>
    public struct Contacto
    {
        private readonly string nombres;     // texto
        private readonly string telefono;    // texto (conserva el 0 inicial)
        private readonly string correo;      // texto
        private readonly char categoria;     // carácter: 'F', 'T' u 'O'
        private readonly int edad;           // entero
        private readonly bool favorito;      // lógico

        public Contacto(string nombres, string telefono, string correo,
                        char categoria, int edad, bool favorito)
        {
            // Se valida de nuevo para que nunca exista un Contacto inválido.
            this.nombres = Validador.Nombres(nombres);
            this.telefono = Validador.Telefono(telefono);
            this.correo = Validador.Correo(correo);
            this.categoria = Validador.Categoria(categoria.ToString());
            this.edad = Validador.Edad(edad.ToString());   // int -> string -> int
            this.favorito = favorito;
        }

        public string Nombres { get { return nombres; } }
        public string Telefono { get { return telefono; } }
        public string Correo { get { return correo; } }
        public char Categoria { get { return categoria; } }
        public int Edad { get { return edad; } }
        public bool Favorito { get { return favorito; } }

        /// <summary>Convierte el carácter de categoría a su nombre completo.</summary>
        public string NombreCategoria
        {
            get
            {
                switch (categoria)
                {
                    case 'F': return "Familia";
                    case 'T': return "Trabajo";
                    default: return "Otro";
                }
            }
        }

        /// <summary>Fila de tabla lista para imprimir en consola.</summary>
        public override string ToString()
        {
            return string.Format("{0,-24} {1,-12} {2,-28} {3,-8} {4,4}   {5}",
                nombres, telefono, correo, NombreCategoria, edad, favorito ? "Sí" : "No");
        }
    }
}
