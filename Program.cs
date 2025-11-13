class Programa
{
    static void Main()
    {
        string[] cedulas =
        {
            "00100200345",
            "00100456789",
            "00100890123",
            "00200123456",
            "00200567890"
        };

        Console.Write("Ingresa la cédula a buscar: ");
        string? cedulaBuscada = Console.ReadLine()!;

        int comparaciones;
        int posicion = BusquedaSecuencial(cedulas, cedulaBuscada, out comparaciones);

        if (posicion != -1)
        {
            Console.WriteLine("Cliente encontrado. Índice: " + posicion);
        }
        else
        {
            Console.WriteLine("Cliente no registrado.");
        }

        Console.WriteLine("Comparaciones realizadas: " + comparaciones);
    }

    static int BusquedaSecuencial(string[] arreglo, string valor, out int comparaciones)
    {
        comparaciones = 0;
        for (int i = 0; i < arreglo.Length; i++)
        {
            comparaciones++;
            if (arreglo[i].Equals(valor))
            {
                return i;
            }
        }
        return -1;
    }
}