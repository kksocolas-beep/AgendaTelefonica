using System;
using System.Text;

namespace AgendaTelefonica
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Para que se vean bien las tildes y la ñ en la consola.
            Console.OutputEncoding = Encoding.UTF8;

            try
            {
                MenuAgenda menu = new MenuAgenda();
                menu.Ejecutar();
            }
            catch (InvalidOperationException)
            {
                // La entrada de la consola se cerró; se termina el programa sin error.
            }
        }
    }
}
