using System;

internal abstract class Figura
{
    public abstract string Descripcion();
    public abstract double Area();
}

internal class Cuadrilatero : Figura
{
    private readonly double baseFigura, altura;
    public Cuadrilatero(double baseFigura, double altura) => (this.baseFigura, this.altura) = (baseFigura, altura);
    public override string Descripcion() => "Cuadrilátero";
    public override double Area() => baseFigura * altura;
}

internal class Triangulo : Figura
{
    private readonly double baseFigura, altura;
    public Triangulo(double baseFigura, double altura) => (this.baseFigura, this.altura) = (baseFigura, altura);
    public override string Descripcion() => "Triángulo";
    public override double Area() => baseFigura * altura / 2;
}

internal class Circulo : Figura
{
    private readonly double radio;
    public Circulo(double radio) => this.radio = radio;
    public override string Descripcion() => "Círculo";
    public override double Area() => Math.PI * radio * radio;
}

internal class App
{
    static int Menu()
    {
        Console.WriteLine("1) Cuadrilátero\n2) Círculo\n3) Triángulo\n4) Salir");
        Console.Write("Opción: ");
        return int.TryParse(Console.ReadLine(), out int op) ? op : -1;
    }

    static double LeerValor(string mensaje)
    {
        Console.Write(mensaje);
        return double.TryParse(Console.ReadLine(), out double val) ? val : throw new FormatException("Entrada inválida");
    }

    static Figura CrearFigura(int opcion)
    {
        return opcion switch
        {
            1 => new Cuadrilatero(LeerValor("Base: "), LeerValor("Altura: ")),
            2 => new Circulo(LeerValor("Radio: ")),
            3 => new Triangulo(LeerValor("Base: "), LeerValor("Altura: ")),
            _ => null
        };
    }

    static void Main()
    {
        while (true)
        {
            Console.Clear();
            int opcion = Menu();
            if (opcion == 4) break;

            try
            {
                Figura figura = CrearFigura(opcion);
                if (figura == null)
                {
                    Console.WriteLine("Opción no válida.");
                }
                else
                {
                    Console.WriteLine($"\nDescripción: {figura.Descripcion()}");
                    Console.WriteLine($"Área: {figura.Area():F2}");
                }
            }
            catch (FormatException ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine("\nPresiona una tecla para continuar...");
            Console.ReadKey();
        }

        Console.WriteLine("Programa finalizado.");
    }
}