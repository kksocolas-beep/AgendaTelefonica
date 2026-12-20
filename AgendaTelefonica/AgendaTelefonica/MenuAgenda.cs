using System;

namespace AgendaTelefonica
{
    /// <summary>
    /// Interfaz de consola: menú principal y lectura de datos con validación.
    /// </summary>
    public class MenuAgenda
    {
        private readonly Agenda agenda;
        private bool salir;

        public MenuAgenda()
        {
            agenda = new Agenda();
            salir = false;
        }

        public void Ejecutar()
        {
            while (!salir)
            {
                MostrarMenu();
                string opcion = Console.ReadLine();
                if (opcion == null) break;   // fin de la entrada

                switch (opcion.Trim())
                {
                    case "1": Registrar(); break;
                    case "2": Visualizar(); break;
                    case "3": Consultar(); break;
                    case "4": MostrarReporte(); break;
                    case "5":
                        salir = true;
                        Console.WriteLine("\nHasta pronto.");
                        break;
                    default:
                        Console.WriteLine("\nOpción no válida. Elija un número del 1 al 5.");
                        break;
                }
            }
        }

        private void MostrarMenu()
        {
            Console.WriteLine();
            Console.WriteLine("===== AGENDA TELEFÓNICA =====");
            Console.WriteLine("1. Registrar contacto");
            Console.WriteLine("2. Visualizar contactos");
            Console.WriteLine("3. Consultar por un criterio");
            Console.WriteLine("4. Reporte de resumen");
            Console.WriteLine("5. Salir");
            Console.Write("Elija una opción: ");
        }

        // ---------- 1. Registrar ----------
        private void Registrar()
        {
            Console.WriteLine("\n--- Registrar contacto ---");

            string nombres = Pedir("Nombres: ", Validador.Nombres);
            string telefono = Pedir("Teléfono (10 dígitos): ", Validador.Telefono);
            string correo = Pedir("Correo: ", Validador.Correo);
            char categoria = Pedir("Categoría (F=Familia, T=Trabajo, O=Otro): ", Validador.Categoria);
            int edad = Pedir("Edad: ", Validador.Edad);
            bool favorito = Pedir("¿Es favorito? (S/N): ", Validador.Favorito);

            try
            {
                agenda.Agregar(new Contacto(nombres, telefono, correo, categoria, edad, favorito));
                Console.WriteLine("\nContacto registrado correctamente.");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("\nNo se pudo registrar: " + ex.Message);
            }
        }

        // Repite la pregunta hasta que la validación acepte el dato.
        private T Pedir<T>(string mensaje, Func<string, T> validar)
        {
            while (true)
            {
                Console.Write(mensaje);
                string entrada = Console.ReadLine();
                if (entrada == null) throw new InvalidOperationException("Entrada finalizada.");
                try
                {
                    return validar(entrada);
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine("  Dato no válido: " + ex.Message);
                }
            }
        }

        // ---------- 2. Visualizar ----------
        private void Visualizar()
        {
            Console.WriteLine("\n--- Lista de contactos ---");
            Imprimir(agenda.ObtenerTodos());
        }

        // ---------- 3. Consultar ----------
        private void Consultar()
        {
            Console.WriteLine("\n--- Consultar contactos ---");
            Console.WriteLine("1. Por nombre");
            Console.WriteLine("2. Por categoría");
            Console.WriteLine("3. Solo favoritos");
            Console.Write("Elija el criterio: ");
            string criterio = (Console.ReadLine() ?? "").Trim();

            switch (criterio)
            {
                case "1":
                    Console.Write("Texto a buscar en el nombre: ");
                    Imprimir(agenda.BuscarPorNombre(Console.ReadLine()));
                    break;
                case "2":
                    char categoria = Pedir("Categoría (F=Familia, T=Trabajo, O=Otro): ", Validador.Categoria);
                    Imprimir(agenda.BuscarPorCategoria(categoria));
                    break;
                case "3":
                    Imprimir(agenda.BuscarFavoritos());
                    break;
                default:
                    Console.WriteLine("Criterio no válido.");
                    break;
            }
        }

        private void Imprimir(Contacto[] lista)
        {
            if (lista.Length == 0)
            {
                Console.WriteLine("No hay contactos para mostrar.");
                return;
            }

            Console.WriteLine(string.Format("{0,-24} {1,-12} {2,-28} {3,-8} {4,4}   {5}",
                "Nombres", "Teléfono", "Correo", "Categ.", "Edad", "Favorito"));
            Console.WriteLine(new string('-', 90));
            for (int i = 0; i < lista.Length; i++)
                Console.WriteLine(lista[i].ToString());
            Console.WriteLine("\nTotal: " + lista.Length + " contacto(s).");
        }

        // ---------- 4. Reporte de resumen ----------
        private void MostrarReporte()
        {
            Console.WriteLine("\n--- Reporte de resumen ---");
            if (agenda.Cantidad == 0)
            {
                Console.WriteLine("Aún no hay contactos registrados.");
                return;
            }

            int[,] matriz = agenda.GenerarMatrizResumen();
            string[] nombresCategoria = { "Familia", "Trabajo", "Otro" };
            int totalNo = 0, totalSi = 0;

            Console.WriteLine(string.Format("{0,-10} {1,12} {2,10} {3,8}",
                "Categoría", "No favorito", "Favorito", "Total"));
            Console.WriteLine(new string('-', 44));
            for (int fila = 0; fila < 3; fila++)
            {
                int no = matriz[fila, 0];
                int si = matriz[fila, 1];
                totalNo += no;
                totalSi += si;
                Console.WriteLine(string.Format("{0,-10} {1,12} {2,10} {3,8}",
                    nombresCategoria[fila], no, si, no + si));
            }
            Console.WriteLine(new string('-', 44));
            Console.WriteLine(string.Format("{0,-10} {1,12} {2,10} {3,8}",
                "Total", totalNo, totalSi, totalNo + totalSi));

            Console.WriteLine();
            Console.WriteLine("Edad promedio de los contactos: " + agenda.PromedioEdad().ToString("F2") + " años");
            Console.WriteLine("Porcentaje de favoritos: " + agenda.PorcentajeFavoritos().ToString("F1") + " %");
        }
    }
}
