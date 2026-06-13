namespace Veterinaria.Modelos
{
    // Clase que representa una mascota registrada en la clínica veterinaria.
    public class Mascota
    {
        // Identificador único de la mascota en la base de datos.
        public int Id { get; set; }

        // Nombre de la mascota.
        public string Nombre { get; set; }

        // Tipo de mascota, por ejemplo: perro, gato, conejo, etc.
        public string Tipo { get; set; }

        // Edad de la mascota.
        public int Edad { get; set; }

        // Nombre del propietario o dueño de la mascota.
        public string Propietario { get; set; }

        // Peso de la mascota en kilogramos.
        public double PesoKilogramos { get; set; }

        // Constructor vacío necesario para crear objetos sin datos iniciales.
        public Mascota()
        {
            Nombre = "";
            Tipo = "";
            Propietario = "";
        }

        // Constructor con parámetros para crear una mascota con todos sus datos principales.
        public Mascota(string nombre, string tipo, int edad, string propietario, double pesoKilogramos)
        {
            Nombre = nombre;
            Tipo = tipo;
            Edad = edad;
            Propietario = propietario;
            PesoKilogramos = pesoKilogramos;
        }

        // Método que devuelve toda la información de la mascota en formato de texto.
        public override string ToString()
        {
            return $"ID: {Id} | Nombre: {Nombre} | Tipo: {Tipo} | Edad: {Edad} años | Propietario: {Propietario} | Peso: {PesoKilogramos} kg";
        }
    }
}