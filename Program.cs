using System;

class Program
{
    static void Main()
    {
        ShowMainMenu();
    }

    static void Pause()
    {
        Console.WriteLine("\nPresione una tecla para continuar...");
        Console.ReadKey();
    }

    static void ActionMsg(string msg)
    {
        Console.WriteLine("\n[INFO] " + msg);
        Pause();
    }

    static void ShowMainMenu()
     {
        Console.WriteLine("Sistema Biblioteca");
    }
    
}
