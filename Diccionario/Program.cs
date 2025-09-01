using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace TraductorBasico
{
    class Program
    {
        // Diccionarios para traducción bidireccional
        private static Dictionary<string, string> inglesAEspanol = new Dictionary<string, string>();
        private static Dictionary<string, string> espanolAIngles = new Dictionary<string, string>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            InicializarDiccionarios();
            MostrarBienvenida();

            bool continuar = true;
            while (continuar)
            {
                MostrarMenu();
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        TraducirFrase();
                        break;
                    case "2":
                        AgregarPalabras();
                        break;
                    case "0":
                        continuar = false;
                        Console.WriteLine("\n¡Gracias por usar el traductor! ¡Hasta luego!");
                        break;
                    default:
                        Console.WriteLine("\nOpción inválida. Por favor, seleccione una opción válida.");
                        break;
                }

                if (continuar)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }

        static void InicializarDiccionarios()
        {
            // Palabras base sugeridas + palabras adicionales
            var palabrasIniciales = new Dictionary<string, string>
            {
                {"time", "tiempo"},
                {"person", "persona"},
                {"year", "año"},
                {"way", "camino"},
                {"day", "día"},
                {"thing", "cosa"},
                {"man", "hombre"},
                {"world", "mundo"},
                {"life", "vida"},
                {"hand", "mano"},
                {"part", "parte"},
                {"child", "niño"},
                {"eye", "ojo"},
                {"woman", "mujer"},
                {"place", "lugar"},
                {"work", "trabajo"},
                {"week", "semana"},
                {"case", "caso"},
                {"point", "punto"},
                {"government", "gobierno"},
                {"company", "empresa"},
                // Palabras adicionales
                {"house", "casa"},
                {"car", "coche"},
                {"book", "libro"},
                {"water", "agua"},
                {"food", "comida"},
                {"friend", "amigo"},
                {"family", "familia"},
                {"love", "amor"},
                {"money", "dinero"},
                {"school", "escuela"},
                {"student", "estudiante"},
                {"teacher", "profesor"},
                {"computer", "computadora"},
                {"phone", "teléfono"},
                {"music", "música"},
                {"movie", "película"},
                {"game", "juego"},
                {"color", "color"},
                {"number", "número"},
                {"name", "nombre"},
                {"city", "ciudad"},
                {"country", "país"},
                {"language", "idioma"},
                {"hello", "hola"},
                {"goodbye", "adiós"},
                {"yes", "sí"},
                {"no", "no"},
                {"please", "por favor"},
                {"thank you", "gracias"},
                {"good", "bueno"},
                {"bad", "malo"},
                {"big", "grande"},
                {"small", "pequeño"},
                {"new", "nuevo"},
                {"old", "viejo"},
                {"beautiful", "hermoso"},
                {"easy", "fácil"},
                {"difficult", "difícil"}
            };

            // Llenar ambos diccionarios
            foreach (var par in palabrasIniciales)
            {
                inglesAEspanol[par.Key.ToLower()] = par.Value.ToLower();
                espanolAIngles[par.Value.ToLower()] = par.Key.ToLower();
            }
        }

        static void MostrarBienvenida()
        {
            Console.Clear();
            Console.WriteLine("═══════════════════════════════════════════");
            Console.WriteLine("    TRADUCTOR BÁSICO INGLÉS ↔ ESPAÑOL");
            Console.WriteLine("═══════════════════════════════════════════");
            Console.WriteLine($"Diccionario actual: {inglesAEspanol.Count} palabras registradas");
            Console.WriteLine();
        }

        static void MostrarMenu()
        {
            Console.WriteLine("==================== MENÚ ====================");
            Console.WriteLine("1. Traducir una frase");
            Console.WriteLine("2. Agregar palabras al diccionario");
            Console.WriteLine("0. Salir");
            Console.WriteLine("===============================================");
            Console.Write("Seleccione una opción: ");
        }

        static void TraducirFrase()
        {
            Console.WriteLine("\n--- TRADUCIR FRASE ---");
            Console.WriteLine("Ingrese la frase a traducir (en inglés o español):");
            string frase = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(frase))
            {
                Console.WriteLine("No ingresó ninguna frase.");
                return;
            }

            string traduccion = ProcesarTraduccion(frase);

            Console.WriteLine("\n--- RESULTADO ---");
            Console.WriteLine($"Frase original: {frase}");
            Console.WriteLine($"Traducción:     {traduccion}");

            // Mostrar estadísticas
            string[] palabrasOriginales = frase.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            string[] palabrasTraducidas = traduccion.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            int palabrasTraducidasCount = 0;
            for (int i = 0; i < Math.Min(palabrasOriginales.Length, palabrasTraducidas.Length); i++)
            {
                if (LimpiarPalabra(palabrasOriginales[i]).ToLower() != LimpiarPalabra(palabrasTraducidas[i]).ToLower())
                {
                    palabrasTraducidasCount++;
                }
            }

            Console.WriteLine($"\nEstadísticas: {palabrasTraducidasCount} de {palabrasOriginales.Length} palabras traducidas");
        }

        static string ProcesarTraduccion(string frase)
        {
            string[] palabras = frase.Split(' ');
            StringBuilder resultado = new StringBuilder();

            for (int i = 0; i < palabras.Length; i++)
            {
                if (i > 0) resultado.Append(" ");

                string palabra = palabras[i];
                string palabraLimpia = LimpiarPalabra(palabra).ToLower();
                string puntuacion = ExtraerPuntuacion(palabra);

                string traduccion = BuscarTraduccion(palabraLimpia);

                // Mantener la capitalización original
                if (traduccion != palabraLimpia)
                {
                    traduccion = AplicarCapitalizacion(traduccion, palabra);
                }
                else
                {
                    traduccion = palabra.Substring(0, palabra.Length - puntuacion.Length);
                }

                resultado.Append(traduccion + puntuacion);
            }

            return resultado.ToString();
        }

        static string BuscarTraduccion(string palabra)
        {
            // Buscar en inglés a español
            if (inglesAEspanol.ContainsKey(palabra))
            {
                return inglesAEspanol[palabra];
            }

            // Buscar en español a inglés
            if (espanolAIngles.ContainsKey(palabra))
            {
                return espanolAIngles[palabra];
            }

            // Si no se encuentra, devolver la palabra original
            return palabra;
        }

        static string LimpiarPalabra(string palabra)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in palabra)
            {
                if (char.IsLetter(c))
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }

        static string ExtraerPuntuacion(string palabra)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in palabra)
            {
                if (!char.IsLetter(c))
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }

        static string AplicarCapitalizacion(string traduccion, string palabraOriginal)
        {
            if (string.IsNullOrEmpty(traduccion) || string.IsNullOrEmpty(palabraOriginal))
                return traduccion;

            string palabraLimpiaOriginal = LimpiarPalabra(palabraOriginal);

            // Si la primera letra es mayúscula, aplicar lo mismo a la traducción
            if (palabraLimpiaOriginal.Length > 0 && char.IsUpper(palabraLimpiaOriginal[0]))
            {
                return char.ToUpper(traduccion[0]) + (traduccion.Length > 1 ? traduccion.Substring(1) : "");
            }

            return traduccion;
        }

        static void AgregarPalabras()
        {
            Console.WriteLine("\n--- AGREGAR PALABRAS AL DICCIONARIO ---");
            Console.WriteLine("Puede agregar palabras en cualquier dirección (Inglés→Español o Español→Inglés)");

            bool continuar = true;
            while (continuar)
            {
                Console.WriteLine("\nIngrese la palabra en el idioma origen (o 'salir' para terminar):");
                string palabraOrigen = Console.ReadLine()?.Trim().ToLower();

                if (string.IsNullOrWhiteSpace(palabraOrigen) || palabraOrigen == "salir")
                {
                    continuar = false;
                    continue;
                }

                Console.WriteLine("Ingrese la traducción:");
                string traduccion = Console.ReadLine()?.Trim().ToLower();

                if (string.IsNullOrWhiteSpace(traduccion))
                {
                    Console.WriteLine("La traducción no puede estar vacía.");
                    continue;
                }

                // Verificar si ya existe
                bool yaExiste = inglesAEspanol.ContainsKey(palabraOrigen) ||
                               espanolAIngles.ContainsKey(palabraOrigen) ||
                               inglesAEspanol.ContainsKey(traduccion) ||
                               espanolAIngles.ContainsKey(traduccion);

                if (yaExiste)
                {
                    Console.WriteLine("¿Desea sobrescribir la traducción existente? (s/n):");
                    string respuesta = Console.ReadLine()?.Trim().ToLower();
                    if (respuesta != "s" && respuesta != "si" && respuesta != "sí")
                    {
                        Console.WriteLine("Palabra no agregada.");
                        continue;
                    }
                }

                // Agregar en ambas direcciones
                inglesAEspanol[palabraOrigen] = traduccion;
                espanolAIngles[traduccion] = palabraOrigen;

                Console.WriteLine($"✓ Palabra agregada: '{palabraOrigen}' ↔ '{traduccion}'");
                Console.WriteLine($"Total de palabras en el diccionario: {inglesAEspanol.Count}");

                Console.WriteLine("\n¿Desea agregar otra palabra? (s/n):");
                string continuar_respuesta = Console.ReadLine()?.Trim().ToLower();
                if (continuar_respuesta != "s" && continuar_respuesta != "si" && continuar_respuesta != "sí")
                {
                    continuar = false;
                }
            }

            Console.WriteLine($"\nProceso completado. Diccionario actual: {inglesAEspanol.Count} palabras.");
        }
    }
}