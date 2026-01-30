using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Consultando_DataeHora
{ 
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Digite o seu nome: ");
            string nome = Console.ReadLine();

            Console.Write("Digite sua idade: ");
            byte idade = byte.Parse(Console.ReadLine());

            Console.WriteLine($" Seja Bem Vindo!! {nome} e sua idade é {idade}");
           
            DateTime DataAtual = DateTime.Now;
            Console.WriteLine(DateTime.Now.ToString());
            Console.WriteLine(DataAtual.ToString());

            DateTime HoraAtual = DateTime.Now;
            Console.Write(HoraAtual.ToString());


            Console.ReadLine(); 
        }
       
    }
           
    
}

    


    
        
    
