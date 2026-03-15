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
     bool exit = false;

        while (!exit)
        {
            Console.Clear();

            Console.WriteLine("===== SISTEMA BIBLIOTECA =====");
            Console.WriteLine("1. Libros");
            Console.WriteLine("2. Usuarios");
            Console.WriteLine("3. Prestamos");
            Console.WriteLine("4. Busquedas");
            Console.WriteLine("5. Guardar / Cargar");
            Console.WriteLine("6. Salir");

            Console.Write("\nSeleccione una opcion: ");
            string op = Console.ReadLine();

            switch (op)
            {
                case "1":
                    ShowBooksMenu();
                    break;

                case "2":
                    ShowUsersMenu();
                    break;

                case "3":
                    ShowLoansMenu();
                    break;

                case "4":
                    ShowSearchMenu();
                    break;

                case "5":
                    ShowPersistenceMenu();
                    break;

                case "6":
                    exit = ConfirmExit();
                    break;

                default:
                    Console.WriteLine("Opcion invalida.");
                    Pause();
                    break;
            }
        }
    }

//static void ShowBooksMenu(){}
//static void ShowUsersMenu(){}
//static void ShowLoansMenu(){}
//static void ShowSearchMenu(){}
//static void ShowPersistenceMenu(){}
//static bool ConfirmExit(){ return true; }

static void ShowBooksMenu()
    {
        bool back = false;

        while (!back)
        {
            Console.Clear();

            Console.WriteLine("----- LIBROS -----");
            Console.WriteLine("1 Registrar libro");
            Console.WriteLine("2 Listar libros");
            Console.WriteLine("3 Actualizar libro");
            Console.WriteLine("4 Eliminar libro");
            Console.WriteLine("0 Volver");

            string op = Console.ReadLine();

            switch (op)
            {
                case "1":
                    ActionMsg("Registrando libro...");
                    break;

                case "2":
                    ActionMsg("Mostrando lista de libros...");
                    break;

                case "3":
                    ActionMsg("Actualizando libro...");
                    break;

                case "4":
                    ActionMsg("Eliminar libro (validar si esta prestado)...");
                    break;

                case "0":
                    back = true;
                    break;
            }
        }
    }

static void ShowUsersMenu()
    {
        bool back = false;

        while (!back)
        {
            Console.Clear();

            Console.WriteLine("----- USUARIOS -----");
            Console.WriteLine("1 Registrar usuario");
            Console.WriteLine("2 Listar usuarios");
            Console.WriteLine("3 Actualizar usuario");
            Console.WriteLine("4 Eliminar usuario");
            Console.WriteLine("0 Volver");

            string op = Console.ReadLine();

            switch (op)
            {
                case "1":
                    ActionMsg("Registrando usuario...");
                    break;

                case "2":
                    ActionMsg("Listando usuarios...");
                    break;

                case "3":
                    ActionMsg("Actualizando usuario...");
                    break;

                case "4":
                    ActionMsg("Eliminar usuario (validar prestamos activos)...");
                    break;

                case "0":
                    back = true;
                    break;
            }
        }
    }    
static void ShowLoansMenu()
    {
        bool back = false;

        while (!back)
        {
            Console.Clear();

            Console.WriteLine("----- PRESTAMOS -----");
            Console.WriteLine("1 Crear prestamo");
            Console.WriteLine("2 Listar prestamos");
            Console.WriteLine("3 Registrar devolucion");
            Console.WriteLine("0 Volver");

            string op = Console.ReadLine();

            switch (op)
            {
                case "1":
                    ActionMsg("Creando prestamo...");
                    break;

                case "2":
                    ActionMsg("Listando prestamos...");
                    break;

                case "3":
                    ActionMsg("Registrando devolucion...");
                    break;

                case "0":
                    back = true;
                    break;
            }
        }
    }
static void ShowSearchMenu()
    {
        bool back = false;

        while (!back)
        {
            Console.Clear();

            Console.WriteLine("----- BUSQUEDAS -----");
            Console.WriteLine("1 Buscar libro");
            Console.WriteLine("2 Buscar usuario");
            Console.WriteLine("0 Volver");

            string op = Console.ReadLine();

            switch (op)
            {
                case "1":
                    ActionMsg("Buscando libro...");
                    break;

                case "2":
                    ActionMsg("Buscando usuario...");
                    break;

                case "0":
                    back = true;
                    break;
            }
        }
    }
static void ShowPersistenceMenu()
    {
        bool back = false;

        while (!back)
        {
            Console.Clear();

            Console.WriteLine("----- DATOS -----");
            Console.WriteLine("1 Guardar datos");
            Console.WriteLine("2 Cargar datos");
            Console.WriteLine("0 Volver");

            string op = Console.ReadLine();

            switch (op)
            {
                case "1":
                    ActionMsg("Guardando datos...");
                    break;

                case "2":
                    ActionMsg("Cargando datos...");
                    break;

                case "0":
                    back = true;
                    break;
            }
        }
    }
static bool ConfirmExit()
    {
        Console.Write("¿Guardar antes de salir? (S/N): ");
        string r = Console.ReadLine().ToUpper();

        if (r == "S")
            ActionMsg("Guardando datos...");

        return true;
    }
}

