// ejercicio: Crear una jerarquia de clases que represente empleados en una empresa
using System;

class Empleado
{
    public string Nombre { get; set; }
    public double Salario { get; set; }
}

class Gerente : Empleado
{
    public void TomarDecision()
    {
        Console.WriteLine($"{Nombre} (Gerente) está tomando una decisión importante.");
    }
}

class Desarrollador : Empleado
{
    public void Programar()
    {
        Console.WriteLine($"{Nombre} (Desarrollador) está programando una aplicación.");
    }
}
