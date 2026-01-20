

using System;

namespace LibraryCheckout
{
    class Program
    {
        static void Main(string[] args)
        {
            string sOutput = "";
            int iCount = 1;
            int iInput;

            Console.WriteLine("Welcome to the Mini Library Checkout System"); //Print welcome message to terminal
            Console.Write("How many books does the visitor want to borrow? "); //Prompt the user
            string sInput = Console.ReadLine(); //Store user input
            Validate(sInput, out  iInput); //Method Call, check value was successfully converted

            if (iInput > 0) //Valid User Input
            {
                Console.WriteLine($"Okay, {iInput} books expected\n"); //Print expected number of books to terminal
                Console.WriteLine("Enter each book title, type done to finish. ");//Give user instructions

                Console.Write("Enter book title: "); //Prompt the user
                string booktitle = Console.ReadLine();//Store user input

                while (booktitle != "done")//Start sentinel loops
                {
                    sOutput += FormatBookEntry(iCount, booktitle);//Call the method and increment
                    iCount++;//Increment the number of books counter
                    Console.Write("Enter book title: "); //Prompt user again
                    booktitle = Console.ReadLine(); //Store user input again
                }
                Console.WriteLine("\n" + sOutput); //Print the result
            }
            else //In case of invalid input
            {
                Console.WriteLine("Invalid Number of Books Entered! "); //Print to terminal
            }

            Console.WriteLine("Thank you for using the Mini Library System. Have a wonderful day! ");
            Console.ReadKey();
        } //Main Method
        static void Validate(string _sInput,out int iInput) //TryParse method
        {
            int.TryParse( _sInput, out iInput);
        } //Method
        static string FormatBookEntry( int _iCount, string _sInput) //Method to format book entries
        {
            string _sOutput = string.Format("{0}. {1}\n", _iCount, _sInput);
           
            return _sOutput;
        }//Method
    }//Class
}//Namespace
