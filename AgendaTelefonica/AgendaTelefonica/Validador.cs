using System;

namespace AgendaTelefonica
{
    /// <summary>
    /// Reglas de validación de cada dato de un contacto.
    /// Cada método devuelve el dato ya convertido al tipo correcto
    /// o lanza ArgumentException con un mensaje claro para el usuario.
    /// </summary>
    public static class Validador
    {
        // texto -> string (limpio)
        public static string Nombres(string entrada)
        {
            string texto = (entrada ?? "").Trim();
            if (texto.Length < 2 || texto.Length > 60)
                throw new ArgumentException("El nombre debe tener entre 2 y 60 caracteres.");

            for (int i = 0; i < texto.Length; i++)
            {
                char c = texto[i];
                if (!char.IsLetter(c) && c != ' ' && c != '.' && c != '-')
                    throw new ArgumentException("El nombre solo puede contener letras y espacios.");
            }
            return texto;
        }

        // texto -> string con 10 dígitos (se guarda como texto para conservar el 0 inicial)
        public static string Telefono(string entrada)
        {
            string texto = (entrada ?? "").Trim();
            if (texto.Length != 10)
                throw new ArgumentException("El teléfono debe tener exactamente 10 dígitos.");
            if (texto[0] != '0')
                throw new ArgumentException("El teléfono debe empezar con 0 (ejemplo: 0991234567).");

            for (int i = 0; i < texto.Length; i++)
            {
                if (!char.IsDigit(texto[i]))
                    throw new ArgumentException("El teléfono solo puede contener números.");
            }
            return texto;
        }

        public static string Correo(string entrada)
        {
            string texto = (entrada ?? "").Trim();
            int arroba = texto.IndexOf('@');

            if (texto.Length == 0 || texto.IndexOf(' ') >= 0)
                throw new ArgumentException("El correo no puede estar vacío ni tener espacios.");
            if (arroba < 1 || arroba != texto.LastIndexOf('@'))
                throw new ArgumentException("El correo debe tener un solo '@' y texto antes de él.");

            int punto = texto.LastIndexOf('.');
            if (punto < arroba + 2 || punto == texto.Length - 1)
                throw new ArgumentException("El correo debe tener un dominio válido (ejemplo: nombre@correo.com).");
            return texto.ToLower();
        }

        // texto -> int (conversión de tipo con control de excepciones)
        public static int Edad(string entrada)
        {
            int edad;
            try
            {
                edad = int.Parse((entrada ?? "").Trim());
            }
            catch (FormatException)
            {
                throw new ArgumentException("La edad debe ser un número entero (ejemplo: 25).");
            }
            catch (OverflowException)
            {
                throw new ArgumentException("La edad ingresada es demasiado grande.");
            }

            if (edad < 0 || edad > 120)
                throw new ArgumentException("La edad debe estar entre 0 y 120 años.");
            return edad;
        }

        // texto -> char: F = Familia, T = Trabajo, O = Otro
        public static char Categoria(string entrada)
        {
            string texto = (entrada ?? "").Trim().ToUpper();
            if (texto.Length != 1 || (texto[0] != 'F' && texto[0] != 'T' && texto[0] != 'O'))
                throw new ArgumentException("Categoría inválida. Use F (Familia), T (Trabajo) u O (Otro).");
            return texto[0];
        }

        // texto -> bool: S = sí, N = no
        public static bool Favorito(string entrada)
        {
            string texto = (entrada ?? "").Trim().ToUpper();
            if (texto == "S") return true;
            if (texto == "N") return false;
            throw new ArgumentException("Responda S (sí) o N (no).");
        }
    }
}
