using System;


namespace _12___Password_Checker_in_C_
{
    internal class Program
    {

        
            static void Main()
            {
                // 1. Be användaren skriva ett lösenord
                Console.Write("Enter your password: ");
                string password1 = Console.ReadLine();

                // 2. Be användaren skriva lösenordet igen
                Console.Write("Enter your password again: ");
                string password2 = Console.ReadLine();

                // 3. Kontrollera att fälten inte är tomma
                if (string.IsNullOrEmpty(password1) || string.IsNullOrEmpty(password2))
                {
                    Console.WriteLine("Please enter a password");
                }
                // 4. Kontrollera att lösenordet är minst 6 tecken
                else if (password1.Length < 6 || password2.Length < 6)
                {
                    Console.WriteLine("Password must be at least 6 characters long");
                }
                // 5. Kontrollera om lösenorden matchar
                else if (password1 == password2)
                {
                    Console.WriteLine("Password match");
                }
                else
                {
                    Console.WriteLine("Passwords do not match");
                }

                Console.WriteLine("Press Enter to close...");
                Console.ReadLine();
            }
        }

    }


