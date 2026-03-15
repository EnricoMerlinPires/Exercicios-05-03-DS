// Feito por Enrico Merlin e Arthur Spina - 2DS
using System;
using System.Collections;
namespace  exercicios
{
    class Program
{
    static void Main()
        {

            System.Console.Write("Qual exercício você irá executar? ");
            int exe = int.Parse(Console.ReadLine());

            switch(exe){
            case 1:
            Atividade.Executar();
            break;
            case 2:
            Atividade2.Executar();
            break;
            case 3:
            Atividade3.Executar();
            break;
            case 4:
            Atividade4.Executar();
            break;
            case 5:
            Atividade5.Executar();
            break;

        }
        }
}
}