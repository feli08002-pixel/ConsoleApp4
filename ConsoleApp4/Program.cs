using System;

namespace ConsoleApp4
{
    class Program
    {
        static void Main(string[] args)
        {


            int summa = 0;
                
                for (int i = 0; i < 5;)
                    {
                    Console.WriteLine("Skriv ett heltal");
                int tal = int.Parse(Console.ReadLine());
                summa += tal;
                i++;
                }
            Console.WriteLine(summa);

            }
            
        

        }
    }

