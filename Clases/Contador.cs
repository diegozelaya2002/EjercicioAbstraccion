public class Contador : Empleado
{
    public int HorasExtras { get; set; }
    public double PagoPorHoraExtra { get; set; }

    public override double CalcularSalarioAnual()
    {
        return (SalarioBase * 12) + (HorasExtras * PagoPorHoraExtra);
    }

    public override void MostrarInformacion()
    {
        Console.WriteLine("******************** CONTADOR ********************");
        Console.WriteLine($"Nombre: {Nombre}");
        Console.WriteLine($"ID: {Id}");
        Console.WriteLine($"Salario Base: ${SalarioBase}");
        Console.WriteLine($"Horas Extras: {HorasExtras}");
        Console.WriteLine($"Pago: ${PagoPorHoraExtra}");
    }
}