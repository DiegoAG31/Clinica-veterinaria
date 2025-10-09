using Clinica-veterinaria.Interfaces;
namespace Services;

public class ConsultaGeneral : IAtendible
{
    public void Atender()
    {
        Console.WriteLine("Atendiendo consulta general");
    }
}