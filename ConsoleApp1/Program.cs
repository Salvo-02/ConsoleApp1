using System;
using System.Runtime.ConstrainedExecution;
using static System.Runtime.InteropServices.JavaScript.JSType;
class Program
{
    static void Main(string[] args)
    {
        //1) Scrivi un programma che calcoli la somma di tutti i numeri da 1 a N, dove N è un numero già assegnato nel codice
        int n = 22;
        int sum = 0;
        for(int i=0; i<=n;i++)
        {
            sum += i;
        }
        Console.WriteLine(sum);
        //2) Scrivi un programma che stampi tutti i numeri pari da 1 a 100 usando un ciclo while.
        int num = 1;
        while (num<=100)
        {
            if(num % 2 == 0)
            {
                Console.WriteLine(num);
            }
            num++;
        }
        //3) Simula un programma in cui l’utente prova a indovinare un numero segreto(es. 7) con tentativi predefiniti.Usa un ciclo do ...while per fermarti solo quando il numero viene indovinato.
        Random numR = new Random();
        int secret = numR.Next(1, 10);
        int indovina = 0;
        Console.WriteLine("il numero random è questo" + secret);
        do
        {
            Console.Write("Indovina il numero:");
            indovina = int.Parse(Console.ReadLine());
            if (secret == indovina)
            {
                Console.WriteLine("Hai indovinato!");
            }
            else
            {
                Console.WriteLine("Hai Sbagliato!");
            }





        }
        while (!(secret == indovina));
    }
}