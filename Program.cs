Gerente gerente = new Gerente();
gerente.Nombre = "Diego Zelaya";
gerente.Id = 1;
gerente.SalarioBase = 1500.00;
gerente.BonoAnual = 3000.00;
gerente.MostrarInformacion();
Console.WriteLine($"Salario Anual: ${gerente.CalcularSalarioAnual()}");
Console.WriteLine();

Desarrollador desarrollador = new Desarrollador();
desarrollador.Nombre = "Fabian Jose";
desarrollador.Id = 2;
desarrollador.SalarioBase = 1700.00;
desarrollador.LenguajePrincipal = "JavaScript";
desarrollador.MostrarInformacion();
Console.WriteLine($"Salario Anual: ${desarrollador.CalcularSalarioAnual()}");
Console.WriteLine();

Contador contador = new Contador();
contador.Nombre = "Omar Andre";
contador.Id = 3;
contador.SalarioBase = 1800.00;
contador.HorasExtras = 20;
contador.PagoPorHoraExtra = 10.00;
contador.MostrarInformacion();
Console.WriteLine($"Salario Anual: ${contador.CalcularSalarioAnual()}");
Console.WriteLine();