using System;

class TemperaturasCiudad
{
    static void Main()
    {
        double[] temp = new double[10];
        double suma = 0;
        int diasMayor30 = 0;

        Console.WriteLine("Registro de temperaturas (10 días)");

        for (int i = 0; i < 10; i++)
        {
            Console.Write($"Ingrese temperatura del día {i + 1}: ");
            temp[i] = double.Parse(Console.ReadLine());
            suma += temp[i];

            if (temp[i] > 30)
                diasMayor30++;
        }

        double max = temp[0];
        double min = temp[0];

        for (int i = 1; i < 10; i++)
        {
            if (temp[i] > max)
                max = temp[i];

            if (temp[i] < min)
                min = temp[i];
        }

        double promedio = suma / 10;

        Console.WriteLine("\nResultados:");
        Console.WriteLine("Temperatura más alta: " + max);
        Console.WriteLine("Temperatura más baja: " + min);
        Console.WriteLine("Promedio de temperaturas: " + promedio);
        Console.WriteLine("Días con temperatura > 30°C: " + diasMayor30);
    }
}
