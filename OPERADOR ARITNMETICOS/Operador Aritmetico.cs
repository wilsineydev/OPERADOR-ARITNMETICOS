namespace OPERADOR
{
    public class Pr
    {

      public static void Main()
      {
            Console.WriteLine("Digite o primeiro numero: ");
            int n = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Digite o segundo numero: ");
            int n1 = Convert.ToInt32(Console.ReadLine());


            int soma = n + n1;
            int sub = n - n1;
            int mult = n * n1;
            int div = n / n1;
            int resto = n % n1;


            Console.WriteLine("A soma é: " + soma);
            Console.WriteLine("A subtração é : " + sub);
            Console.WriteLine("A multiplicação é: " + mult);
            Console.WriteLine("A divisão é : " + div);
            Console.WriteLine("O resto da divisão é: " + resto);
         


      }

    }

 

}