using System;
using System.Security.Principal;

namespace HelloWorld_Dodge_Tuff
{ 
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("What is your frist name of your vessle?");// Asks the user for a first name for there Vessle
            string firstName = Console.ReadLine();                       // Assigns User input to a first name for there Vessle
            Console.WriteLine("What is you last name of your vessle?"); //Asks for a last name for there Vessle
            string lastName = Console.ReadLine();//Assigns User to input a last name for there Vessle 

            Console.WriteLine($"{firstName} {lastName} what a wounderful choice for a name");// Tells the User there Name is Wounderful
            Console.WriteLine("Are you satisfied with your name? Yes or No");//Asks the User if there Satisfied with there name 
            Console.ReadLine();// User answers the Qusetion with Yes or No or anything because im not that smart to do that yet
            Console.WriteLine("Well it doesn't matter it wasn't your choice to begin with....was it?"); // Tells the User they never had a choice 
            Console.WriteLine("=)");// =)
        }
    }
}
