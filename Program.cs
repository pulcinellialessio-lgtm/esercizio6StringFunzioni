namespace esercizio6StringFunzioni
{
    internal class Program
    {
        static void es6(string frase)
        {
            frase = frase.ToLower();
            frase = frase.Trim();

            string[] array = frase.Split(' ');

            for(int i = 0; i < array.Length; i++)
            {
                Console.Write(array[i]);
                Console.Write("-");
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Dimmi una frase");
            string frase = Convert.ToString(Console.ReadLine());

            es6(frase);
        }
    }
}
