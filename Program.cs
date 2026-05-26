using System;

class Program
{
    static void Main(string[] args)
    {
        string cedula;
        string nombre;
        int tipo;
        float horas;
        float precio;

        float salario;
        float aumento;
        float bruto;
        float deduccion;
        float neto;

        string opcion = "s";

        while (opcion == "s")
        {
            Console.Write("Cedula: ");
            cedula = Console.ReadLine();

            Console.Write("Nombre: ");
            nombre = Console.ReadLine();

            Console.Write("Tipo (1-Operario, 2-Tecnico, 3-Profesional): ");
            tipo = int.Parse(Console.ReadLine());

            Console.Write("Horas trabajadas: ");
            horas = float.Parse(Console.ReadLine());

            Console.Write("Precio por hora: ");
            precio = float.Parse(Console.ReadLine());

            salario = horas * precio;

            if (tipo == 1)
            {
                aumento = salario * 0.15f;
            }
            else if (tipo == 2)
            {
                aumento = salario * 0.10f;
            }
            else
            {
                aumento = salario * 0.05f;
            }

            bruto = salario + aumento;

            deduccion = bruto * 0.0917f;

            neto = bruto - deduccion;

            Console.WriteLine("Cedula: " + cedula);
            Console.WriteLine("Nombre: " + nombre);
            Console.WriteLine("Salario: " + salario);
            Console.WriteLine("Aumento: " + aumento);
            Console.WriteLine("Salario Bruto: " + bruto);
            Console.WriteLine("Deduccion: " + deduccion);
            Console.WriteLine("Salario Neto: " + neto);

            Console.Write("Desea ingresar otro (s/n): ");
            opcion = Console.ReadLine();
        }

        Console.WriteLine("Fin del programa");
        Console.ReadLine();
    }
}
