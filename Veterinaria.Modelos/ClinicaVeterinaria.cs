using Microsoft.Data.Sqlite;

namespace Veterinaria.Modelos
{
    // Clase encargada de administrar las mascotas y la conexión con SQLite.
    public class ClinicaVeterinaria
    {
        // Cadena de conexión hacia la base de datos SQLite.
        private readonly string cadenaConexion;

        // Constructor que recibe la ruta del archivo de base de datos.
        public ClinicaVeterinaria(string rutaBaseDatos)
        {
            cadenaConexion = $"Data Source={rutaBaseDatos}";
            CrearBaseDeDatos();
        }

        // Crea la tabla Mascotas si todavía no existe.
        public void CrearBaseDeDatos()
        {
            using (var conexion = new SqliteConnection(cadenaConexion))
            {
                conexion.Open();

                string consulta = @"
                    CREATE TABLE IF NOT EXISTS Mascotas (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Nombre TEXT NOT NULL,
                        Tipo TEXT NOT NULL,
                        Edad INTEGER NOT NULL,
                        Propietario TEXT NOT NULL,
                        PesoKilogramos REAL NOT NULL
                    );
                ";

                using (var comando = new SqliteCommand(consulta, conexion))
                {
                    comando.ExecuteNonQuery();
                }
            }
        }

        // Registra una nueva mascota en la base de datos.
        public void RegistrarMascota(Mascota mascota)
        {
            using (var conexion = new SqliteConnection(cadenaConexion))
            {
                conexion.Open();

                string consulta = @"
                    INSERT INTO Mascotas (Nombre, Tipo, Edad, Propietario, PesoKilogramos)
                    VALUES (@Nombre, @Tipo, @Edad, @Propietario, @PesoKilogramos);
                ";

                using (var comando = new SqliteCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@Nombre", mascota.Nombre);
                    comando.Parameters.AddWithValue("@Tipo", mascota.Tipo);
                    comando.Parameters.AddWithValue("@Edad", mascota.Edad);
                    comando.Parameters.AddWithValue("@Propietario", mascota.Propietario);
                    comando.Parameters.AddWithValue("@PesoKilogramos", mascota.PesoKilogramos);

                    comando.ExecuteNonQuery();
                }
            }
        }

        // Obtiene todas las mascotas registradas.
        public List<Mascota> ListarMascotas()
        {
            List<Mascota> mascotas = new List<Mascota>();

            using (var conexion = new SqliteConnection(cadenaConexion))
            {
                conexion.Open();

                string consulta = "SELECT Id, Nombre, Tipo, Edad, Propietario, PesoKilogramos FROM Mascotas;";

                using (var comando = new SqliteCommand(consulta, conexion))
                using (var lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        Mascota mascota = new Mascota
                        {
                            Id = lector.GetInt32(0),
                            Nombre = lector.GetString(1),
                            Tipo = lector.GetString(2),
                            Edad = lector.GetInt32(3),
                            Propietario = lector.GetString(4),
                            PesoKilogramos = lector.GetDouble(5)
                        };

                        mascotas.Add(mascota);
                    }
                }
            }

            return mascotas;
        }

        // Busca mascotas por nombre.
        public List<Mascota> BuscarPorNombre(string nombre)
        {
            List<Mascota> mascotas = new List<Mascota>();

            using (var conexion = new SqliteConnection(cadenaConexion))
            {
                conexion.Open();

                string consulta = @"
                    SELECT Id, Nombre, Tipo, Edad, Propietario, PesoKilogramos 
                    FROM Mascotas
                    WHERE Nombre LIKE @Nombre;
                ";

                using (var comando = new SqliteCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@Nombre", "%" + nombre + "%");

                    using (var lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            Mascota mascota = new Mascota
                            {
                                Id = lector.GetInt32(0),
                                Nombre = lector.GetString(1),
                                Tipo = lector.GetString(2),
                                Edad = lector.GetInt32(3),
                                Propietario = lector.GetString(4),
                                PesoKilogramos = lector.GetDouble(5)
                            };

                            mascotas.Add(mascota);
                        }
                    }
                }
            }

            return mascotas;
        }

        // Obtiene la mascota con mayor peso.
        public Mascota? ObtenerMascotaMayorPeso()
        {
            using (var conexion = new SqliteConnection(cadenaConexion))
            {
                conexion.Open();

                string consulta = @"
                    SELECT Id, Nombre, Tipo, Edad, Propietario, PesoKilogramos
                    FROM Mascotas
                    ORDER BY PesoKilogramos DESC
                    LIMIT 1;
                ";

                using (var comando = new SqliteCommand(consulta, conexion))
                using (var lector = comando.ExecuteReader())
                {
                    if (lector.Read())
                    {
                        return new Mascota
                        {
                            Id = lector.GetInt32(0),
                            Nombre = lector.GetString(1),
                            Tipo = lector.GetString(2),
                            Edad = lector.GetInt32(3),
                            Propietario = lector.GetString(4),
                            PesoKilogramos = lector.GetDouble(5)
                        };
                    }
                }
            }

            return null;
        }
    }
}