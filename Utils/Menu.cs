using System;

namespace DefaultNamespace;

public class Menu
{
    public void Mostrar()
    {
        while (true)
        {
            Console.WriteLine("\n--- Menú Principal ---");
            Console.WriteLine("1. Menú Cliente");
            Console.WriteLine("2. Menú Mascota");
            Console.WriteLine("3. Menú Veterinario");
            Console.WriteLine("4. Menú de Citas");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    new MenuClient().Mostrar();
                    break;
                case "2":
                    new MenuPet().Mostrar();
                    break;
                case "3":
                    new MenuVeterinary().Mostrar();
                    break;
                case "4":
                    new MenuAppointment().Mostrar();
                    break;
                case "0":
                    Console.WriteLine("Saliendo...");
                    return;
                default:
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    break;
            }
        }
    }
}