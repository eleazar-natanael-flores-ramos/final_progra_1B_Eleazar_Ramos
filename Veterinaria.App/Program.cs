using Veterinaria.Modelos;

class Program
{
    static void Main(string[] args)
    {
        // Ruta donde se guardará la base de datos SQLite.
        string rutaBaseDatos = @"C:\Users\FirstCash\source\repos\FINAL-VETERINARIA-1B\Veterinaria.App\veterinaria.db";

        // Se crea el objeto principal de la clínica veterinaria.
        // Este objeto se encarga de registrar, listar y buscar mascotas.
        ClinicaVeterinaria clinica = new ClinicaVeterinaria(rutaBaseDatos);

        int opcion;

        // Ciclo principal del programa.
        // Permite que el menú se siga mostrando hasta que el usuario decida salir.
        do
        {
            Console.Clear();
            Console.WriteLine("======================================");
            Console.WriteLine("     CLÍNICA VETERINARIA - SISTEMA    ");
            Console.WriteLine("======================================");
            Console.WriteLine("1. Registrar nueva mascota");
            Console.WriteLine("2. Listar todas las mascotas");
            Console.WriteLine("3. Buscar mascota por nombre");
            Console.WriteLine("4. Mostrar mascota con mayor peso");
            Console.WriteLine("5. Salir");
            Console.WriteLine("======================================");
            Console.Write("Seleccione una opción: ");

            bool opcionValida = int.TryParse(Console.ReadLine(), out opcion);

            if (!opcionValida)
            {
                Console.WriteLine("\nDebe ingresar un número válido.");
                Pausar();
                continue;
            }

            switch (opcion)
            {
                case 1:
                    RegistrarMascota(clinica);
                    break;

                case 2:
                    ListarMascotas(clinica);
                    break;

                case 3:
                    BuscarMascota(clinica);
                    break;

                case 4:
                    MostrarMascotaMayorPeso(clinica);
                    break;

                case 5:
                    Console.WriteLine("\nSaliendo del sistema...");
                    break;

                default:
                    Console.WriteLine("\nOpción no válida. Intente nuevamente.");
                    Pausar();
                    break;
            }

        } while (opcion != 5);
    }

    // Método para registrar una nueva mascota.
    static void RegistrarMascota(ClinicaVeterinaria clinica)
    {
        Console.Clear();
        Console.WriteLine("===== REGISTRAR NUEVA MASCOTA =====");

        Console.Write("Nombre de la mascota: ");
        string nombre = Console.ReadLine() ?? "";

        Console.Write("Tipo de mascota, por ejemplo perro, gato, conejo: ");
        string tipo = Console.ReadLine() ?? "";

        Console.Write("Edad de la mascota: ");
        int edad;
        while (!int.TryParse(Console.ReadLine(), out edad) || edad < 0)
        {
            Console.Write("Ingrese una edad válida: ");
        }

        Console.Write("Nombre del propietario: ");
        string propietario = Console.ReadLine() ?? "";

        Console.Write("Peso en kilogramos: ");
        double peso;
        while (!double.TryParse(Console.ReadLine(), out peso) || peso <= 0)
        {
            Console.Write("Ingrese un peso válido: ");
        }

        Mascota mascota = new Mascota(nombre, tipo, edad, propietario, peso);

        clinica.RegistrarMascota(mascota);

        Console.WriteLine("\nMascota registrada correctamente.");
        Pausar();
    }

    // Método para listar todas las mascotas registradas.
    static void ListarMascotas(ClinicaVeterinaria clinica)
    {
        Console.Clear();
        Console.WriteLine("===== LISTADO DE MASCOTAS =====");

        List<Mascota> mascotas = clinica.ListarMascotas();

        if (mascotas.Count == 0)
        {
            Console.WriteLine("No hay mascotas registradas.");
        }
        else
        {
            foreach (Mascota mascota in mascotas)
            {
                Console.WriteLine(mascota);
            }
        }

        Pausar();
    }

    // Método para buscar mascotas por nombre.
    static void BuscarMascota(ClinicaVeterinaria clinica)
    {
        Console.Clear();
        Console.WriteLine("===== BUSCAR MASCOTA POR NOMBRE =====");

        Console.Write("Ingrese el nombre o parte del nombre de la mascota: ");
        string nombre = Console.ReadLine() ?? "";

        List<Mascota> resultados = clinica.BuscarPorNombre(nombre);

        if (resultados.Count == 0)
        {
            Console.WriteLine("\nNo se encontraron mascotas con ese nombre.");
        }
        else
        {
            Console.WriteLine("\nResultados encontrados:");

            foreach (Mascota mascota in resultados)
            {
                Console.WriteLine(mascota);
            }
        }

        Pausar();
    }

    // Método para mostrar la mascota con mayor peso.
    static void MostrarMascotaMayorPeso(ClinicaVeterinaria clinica)
    {
        Console.Clear();
        Console.WriteLine("===== MASCOTA CON MAYOR PESO =====");

        Mascota? mascota = clinica.ObtenerMascotaMayorPeso();

        if (mascota == null)
        {
            Console.WriteLine("No hay mascotas registradas.");
        }
        else
        {
            Console.WriteLine("La mascota con mayor peso es:");
            Console.WriteLine(mascota);
        }

        Pausar();
    }

    // Método auxiliar para pausar la consola.
    static void Pausar()
    {
        Console.WriteLine("\nPresione ENTER para continuar...");
        Console.ReadLine();
    }
}