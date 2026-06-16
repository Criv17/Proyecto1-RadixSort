using System;

class EjemploRadixSort
{
    //función principal de Radix Sort
    static void RadixSort(int[] arr)
    {
        //encontrar el número máximo para saber la cantidad de dígitos
        int max = arr[0];
        foreach (int num in arr)
            if (num > max) max = num;

        //aplicar Counting Sort para cada dígito (unidades, decenas, centenas...)
        for (int exp = 1; max / exp > 0; exp *= 10)
            CountingSortpordigito(arr, exp);
    }

    //counting Sort estable aplicado según el dígito correspondiente a 'exp'
    static void CountingSortpordigito(int[] arr, int exp)
    {
        int n = arr.Length;
        int[] output = new int[n];
        int[] count = new int[10];

        //contar las ocurrencias de cada dígito (0-9)
        for (int i = 0; i < n; i++)
        {
            int digito = (arr[i] / exp) % 10;
            count[digito]++;
        }

        //acumular las posiciones
        for (int i = 1; i < 10; i++)
            count[i] += count[i - 1];

        //construir el arreglo de salida (derecha a izquierda para cambiar lugares si se da el caso)
        for (int i = n - 1; i >= 0; i--)
        {
            int digito = (arr[i] / exp) % 10;
            output[count[digito] - 1] = arr[i];
            count[digito]--;
        }

        //copiar el resultado al arreglo original
        Array.Copy(output, arr, n);
    }

    static void Main()
    {
        int[] datos = { 170, 45, 75, 90, 802, 24, 2, 66 };

        Console.WriteLine("Arreglo original: " + string.Join(", ", datos));

        RadixSort(datos);

        Console.WriteLine("Arreglo ordenado: " + string.Join(", ", datos));
    }
}