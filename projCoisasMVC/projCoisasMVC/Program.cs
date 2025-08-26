using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projCoisasMVC
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Coisas minhasCoisas = new Coisas(10);
            Console.WriteLine(minhasCoisas.mostrar());
            Console.WriteLine(
                minhasCoisas.adicionar(new Coisa(1, "Caneta azul")) ?
                "Foi" : "Não foi");
            Console.WriteLine(
                minhasCoisas.adicionar(new Coisa(2, "Caneta amarela")) ?
                "Foi" : "Não foi");
            Console.WriteLine(
                minhasCoisas.adicionar(new Coisa(3, "Caneta verde")) ?
                "Foi" : "Não foi");
            Console.WriteLine(
                minhasCoisas.adicionar(new Coisa(4, "Caneta branca")) ?
                "Foi" : "Não foi");
            Console.WriteLine(
                minhasCoisas.adicionar(new Coisa(5, "Caneta vermelha")) ?
                "Foi" : "Não foi");
            Console.WriteLine(
                minhasCoisas.adicionar(new Coisa(6, "Caneta cinza")) ?
                "Foi" : "Não foi");
            Console.WriteLine(
                minhasCoisas.adicionar(new Coisa(7, "Caneta rosa")) ?
                "Foi" : "Não foi");
            Console.WriteLine(
                minhasCoisas.adicionar(new Coisa(8, "Caneta laranja")) ?
                "Foi" : "Não foi");
            Console.WriteLine(
                minhasCoisas.adicionar(new Coisa(9, "Caneta violeta")) ?
                "Foi" : "Não foi");
            Console.WriteLine(
                minhasCoisas.adicionar(new Coisa(10, "Caneta preta")) ?
                "Foi" : "Não foi");
            Console.WriteLine(
                minhasCoisas.adicionar(new Coisa(11, "Lapis")) ?
                "Foi" : "Não foi");
            Console.WriteLine(minhasCoisas.mostrar());

            Coisa coisaPesquisada = new Coisa(7);
            Coisa coisaEncontrada = minhasCoisas.pesquisar(coisaPesquisada);
            if (coisaEncontrada.Id == -1)
            {
                Console.WriteLine("Não encontrou");
            }
            else
            {
                Console.WriteLine(coisaEncontrada.ToString());
            }

            Coisa coisaPesquisada1 = new Coisa(77);
            Coisa coisaEncontrada1 = minhasCoisas.pesquisar(coisaPesquisada1);
            if (coisaEncontrada1.Id == -1)
            {
                Console.WriteLine("Não encontrou");
            }
            else
            {
                Console.WriteLine(coisaEncontrada1.ToString());
            }

            Console.WriteLine(minhasCoisas.remover(new Coisa(5)) ?
                "Removeu" : "Não encontrou");
            Console.WriteLine(minhasCoisas.mostrar());

            Console.WriteLine(
                minhasCoisas.adicionar(new Coisa(11, "Lapis")) ?
                "Foi" : "Não foi");
            Console.WriteLine(minhasCoisas.mostrar());

        }
    }
}
