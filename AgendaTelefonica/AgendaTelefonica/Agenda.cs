using System;

namespace AgendaTelefonica
{
    /// <summary>
    /// Guarda los contactos en un VECTOR (arreglo) de registros Contacto
    /// y genera el reporte con una MATRIZ (arreglo bidimensional).
    /// El vector crece duplicando su tamaño cuando se llena.
    /// </summary>
    public class Agenda
    {
        private const int CapacidadInicial = 4;

        private Contacto[] contactos;   // vector de registros
        private int cantidad;           // cuántos espacios están realmente ocupados

        public Agenda()
        {
            contactos = new Contacto[CapacidadInicial];
            cantidad = 0;
        }

        public int Cantidad { get { return cantidad; } }

        // ---------- Registrar ----------
        public void Agregar(Contacto nuevo)
        {
            if (ExisteTelefono(nuevo.Telefono))
                throw new InvalidOperationException("Ya existe un contacto con ese teléfono.");

            if (cantidad == contactos.Length)
                Ampliar();

            contactos[cantidad] = nuevo;
            cantidad++;
        }

        private bool ExisteTelefono(string telefono)
        {
            for (int i = 0; i < cantidad; i++)
            {
                if (contactos[i].Telefono == telefono) return true;
            }
            return false;
        }

        // Crea un vector más grande y copia los datos (los vectores tienen tamaño fijo).
        private void Ampliar()
        {
            Contacto[] nuevoVector = new Contacto[contactos.Length * 2];
            for (int i = 0; i < cantidad; i++)
                nuevoVector[i] = contactos[i];
            contactos = nuevoVector;
        }

        // ---------- Visualizar ----------
        public Contacto[] ObtenerTodos()
        {
            return Filtrar(c => true);
        }

        // ---------- Consultar ----------
        public Contacto[] BuscarPorNombre(string texto)
        {
            string buscado = (texto ?? "").Trim().ToLower();
            return Filtrar(c => c.Nombres.ToLower().Contains(buscado));
        }

        public Contacto[] BuscarPorCategoria(char categoria)
        {
            return Filtrar(c => c.Categoria == categoria);
        }

        public Contacto[] BuscarFavoritos()
        {
            return Filtrar(c => c.Favorito);
        }

        // Recorre el vector y devuelve otro vector solo con los que cumplen la condición.
        private Contacto[] Filtrar(Func<Contacto, bool> condicion)
        {
            int total = 0;
            for (int i = 0; i < cantidad; i++)
                if (condicion(contactos[i])) total++;

            Contacto[] resultado = new Contacto[total];
            int pos = 0;
            for (int i = 0; i < cantidad; i++)
            {
                if (condicion(contactos[i]))
                {
                    resultado[pos] = contactos[i];
                    pos++;
                }
            }
            return resultado;
        }

        // ---------- Reporte de resumen ----------
        /// <summary>
        /// Matriz 3 x 2: filas = categoría (Familia, Trabajo, Otro),
        /// columnas = condición de favorito (0 = no favorito, 1 = favorito).
        /// </summary>
        public int[,] GenerarMatrizResumen()
        {
            int[,] matriz = new int[3, 2];
            for (int i = 0; i < cantidad; i++)
            {
                int fila;
                switch (contactos[i].Categoria)
                {
                    case 'F': fila = 0; break;
                    case 'T': fila = 1; break;
                    default: fila = 2; break;
                }
                int columna = contactos[i].Favorito ? 1 : 0;
                matriz[fila, columna]++;
            }
            return matriz;
        }

        /// <summary>Promedio de edad (número real). Usa conversión explícita int -> double.</summary>
        public double PromedioEdad()
        {
            if (cantidad == 0) return 0.0;
            int suma = 0;
            for (int i = 0; i < cantidad; i++)
                suma += contactos[i].Edad;
            return (double)suma / cantidad;
        }

        /// <summary>Porcentaje de contactos favoritos (número real).</summary>
        public double PorcentajeFavoritos()
        {
            if (cantidad == 0) return 0.0;
            int favoritos = 0;
            for (int i = 0; i < cantidad; i++)
                if (contactos[i].Favorito) favoritos++;
            return (double)favoritos * 100 / cantidad;
        }
    }
}
