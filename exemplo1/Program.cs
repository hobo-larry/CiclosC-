namespace exemplo1;

class Program
{
    static void Main(string[] args)
    {
        //Ciclos ou extruturas de repetição
        //do.. while(condicao)
        //while(condicao)

        int numero = 0;

        do
        {
            Console.WriteLine(numero);
            numero++;

        } while (numero<=20);

        //Quando sai do ciclo anterior  numero = 21
        
        while (numero > 0)
        {
            //corpo do ciclo
            numero--;
            Console.WriteLine(numero);
        }
    }
}