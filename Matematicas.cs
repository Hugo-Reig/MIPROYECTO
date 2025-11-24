public class Matematicas
{
    public static int MaximoComunDivisor(int a, int b)

    {

        while (b != 0)

        {

            int temp = b;

            b = a % b;

            a = temp;

        }

        return a;

    }
}