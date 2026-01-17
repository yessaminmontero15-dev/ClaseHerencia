using System;

public class Empleado
{
    public string Nombre { get; set; }

    public double Salario { get; set;  }
    
    public void Saludar()
    {
        Console.WriteLine($"Hola, mi nombre es {Nombre}. ");
    }

}

public class Desarrollador : Empleado 
{ 
    public string LenguajePrincipal { get; set; }


    public void MostrarStack()
    {
        Console.WriteLine($"Especialidad :" + $"Programacion en {LenguajePrincipal}");
        Console.WriteLine($"Mi salario es:{Salario}");

    }    
}

class Program
{
    static void Main(string[] arg)
    {
        Desarrollador dev = new Desarrollador();
        
        dev.Nombre = "Josefa";
        dev.Salario = 3500;

        dev.LenguajePrincipal = "C#";

        dev.Saludar();
        dev.MostrarStack();

        Console.ReadKey();
    }
}