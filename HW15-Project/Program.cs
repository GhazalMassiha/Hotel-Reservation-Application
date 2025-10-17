using System;
using Microsoft.EntityFrameworkCore;
using HW15_Project.Infrastructure.Persistence;
using HW15_Project.Infrastructure.Repositories;
using HW15_Project.ApplicationServices.Services;
using HW15_Project.Interfaces.RepositoryContracts;
using HW15_Project.Interfaces.ServiceContracts;
using HW15_Project.Domain.Enums;
using HW15_Project.Domain.Entities;

class Program
{
    private static IUserService _userService;
    private static IRoomService _roomService;
    private static IReservationService _reservationService;

    static void Main(string[] args)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(@"Server=DESKTOP-DSN9OLT\SQLEXPRESS;Database=HW15-HotelDB;Integrated Security=true;TrustServerCertificate=true;")
            .Options;
        var dbContext = new AppDbContext(options);

        IUserRepository userRepo = new EFUserRepository(dbContext);
        IRoomRepository roomRepo = new EFRoomRepository(dbContext);
        IReservationRepository reservationRepo = new EFReservationRepository(dbContext);

        _userService = new UserService(userRepo);
        _roomService = new RoomService(roomRepo);
        _reservationService = new ReservationService(reservationRepo, roomRepo);

        ShowMainMenu();
    }

    static void ShowMainMenu()
    {
        while (true)
        {
            Console.Clear();
            string title = @"
 _   _       _       _    ____                                _   _             
 | | | | ___ | |_ ___| |  |  _ \ ___  ___  ___ _ ____   ____ _| |_(_) ___  _ __  
 | |_| |/ _ \| __/ _ \ |  | |_) / _ \/ __|/ _ \ '__\ \ / / _` | __| |/ _ \| '_ \ 
 |  _  | (_) | ||  __/ |  |  _ <  __/\__ \  __/ |   \ V / (_| | |_| | (_) | | | |
 |_| |_|\___/ \__\___|_|  |_| \_\___||___/\___|_|    \_/ \__,_|\__|_|\___/|_| |_|
                                                                                
 ";
            Console.WriteLine(title);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.ResetColor();
            Console.WriteLine("________________________________________________");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("1. Login");
            Console.WriteLine("2. Register");
            Console.WriteLine("0. Exit");
            Console.ResetColor();
            Console.WriteLine("________________________________________________");
            Console.WriteLine();

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    HandleLogin();
                    Console.ReadKey();
                    break;

                case "2":
                    HandleRegister();
                    Console.ReadKey();
                    break;

                case "0":
                    return;

                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nInvalid Choice. Press Any Key To Retry.");
                    Console.ResetColor();
                    Console.ReadKey();
                    break;
            }
        }
    }

    static void HandleLogin()
    {
        Console.Write("\nUsername: ");
        string username = Console.ReadLine()!;
        Console.Write("\n\nPassword: ");
        string password = Console.ReadLine()!;

        try
        {
            var user = _userService.Login(username, password);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n\nWelcome, {user.Username} !");
            Console.ResetColor();
            Console.ReadKey();

            switch (user.Role)
            {
                case RoleEnum.Admin:
                    AdminMenu(user);
                    break;

                case RoleEnum.Receptionist:
                    ReceptionistMenu(user);
                    break;

                case RoleEnum.NormalUser:
                    NormalUserMenu(user);
                    break;

                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nUnknown Role. Press Any Key To Return To Main Menu.");
                    Console.ResetColor();
                    Console.ReadKey();
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nLogin Failed: " + ex.Message);
            Console.ResetColor();
            Console.ReadKey();
        }
    }

    static void HandleRegister()
    {
        Console.Write("\nUsername: ");
        string username = Console.ReadLine()!;
        Console.Write("\n\nPassword: ");
        string password = Console.ReadLine()!;

        Console.Write("\n\nRole (Admin = 1 / Receptionist = 2 / NormalUser = 3): ");
        string roleText = Console.ReadLine()!;

        if (!Enum.TryParse<RoleEnum>(roleText, out RoleEnum role))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nInvalid Role Selection. Registration Failed");
            Console.ResetColor();
            Console.ReadKey();
            return;
        }

        try
        {
            _userService.Register(username, password, role);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nRegistration Successful!");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nRegister Failed: " + ex.Message);
            Console.ResetColor();
        }
        Console.ReadKey();
    }

    static void AdminMenu(User user)
    {
        while (true)
        {
            Console.Clear();
            string title = @"
 
     _       _           _          __  __                  
    / \   __| |_ __ ___ (_)_ __    |  \/  | ___ _ __  _   _ 
   / _ \ / _` | '_ ` _ \| | '_ \   | |\/| |/ _ \ '_ \| | | |
  / ___ \ (_| | | | | | | | | | |  | |  | |  __/ | | | |_| |
 /_/   \_\__,_|_| |_| |_|_|_| |_|  |_|  |_|\___|_| |_|\__,_|
                                                           
                                                
 ";
            Console.WriteLine(title);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.ResetColor();
            Console.WriteLine("________________________________________________");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("1. Add New Room");
            Console.WriteLine("2. View All Rooms");
            Console.WriteLine("0. Logout");
            Console.ResetColor();
            Console.WriteLine("________________________________________________");
            Console.WriteLine();

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddRoomFlow();
                    Console.ReadKey();
                    break;

                case "2":
                    _roomService.PrintAllRooms();
                    Console.ReadKey();
                    break;

                case "0":
                    return;

                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nInvalid Choice.");
                    Console.ResetColor();
                    Console.ReadKey();
                    break;
            }
        }
    }

    static void ReceptionistMenu(User user)
    {
        while (true)
        {
            Console.Clear();
            string title = @"
 
  ____                     _   _             _     _      __  __                  
 |  _ \ ___  ___ ___ _ __ | |_(_) ___  _ __ (_)___| |_   |  \/  | ___ _ __  _   _ 
 | |_) / _ \/ __/ _ \ '_ \| __| |/ _ \| '_ \| / __| __|  | |\/| |/ _ \ '_ \| | | |
 |  _ <  __/ (_|  __/ |_) | |_| | (_) | | | | \__ \ |_   | |  | |  __/ | | | |_| |
 |_| \_\___|\___\___| .__/ \__|_|\___/|_| |_|_|___/\__|  |_|  |_|\___|_| |_|\__,_|
                    |_|                                                                                                                     
                                                
 ";
            Console.WriteLine(title);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.ResetColor();
            Console.WriteLine("________________________________________________");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("1. Create Reservation For User");
            Console.WriteLine("2. View Pending Requests");
            Console.WriteLine("3. Confirm Reservation");
            Console.WriteLine("4. View Cancellation Requests");
            Console.WriteLine("5. Cancel Reservation");
            Console.WriteLine("0. Logout");
            Console.ResetColor();
            Console.WriteLine("________________________________________________");
            Console.WriteLine();

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateReservationForUser();
                    Console.ReadKey();
                    break;

                case "2":
                    _reservationService.PrintPendingRequests();
                    Console.ReadKey();
                    break;

                case "3":
                    _reservationService.PrintPendingRequests();

                    Console.Write("\nReservation ID To Confirm: ");
                    if (int.TryParse(Console.ReadLine(), out int confId))
                    {
                        try
                        {
                            _reservationService.ConfirmReservation(confId);
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("\nReservation Confirmed.");
                            Console.ResetColor();
                        }
                        catch (Exception ex)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nError: " + ex.Message);
                            Console.ResetColor();
                        }
                    }
                    Console.ReadKey();
                    break;

                case "4":
                    _reservationService.PrintCancellationRequests();
                    Console.ReadKey();
                    break;

                case "5":
                    _reservationService.PrintCancellationRequests();

                    Console.Write("\nReservation ID To Cancel: ");
                    if (int.TryParse(Console.ReadLine(), out int cancelId))
                    {
                        try
                        {
                            _reservationService.CancelReservation(cancelId);
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("\nReservation Canceled.");
                            Console.ResetColor();
                        }
                        catch (Exception ex)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nError: " + ex.Message);
                            Console.ResetColor();
                        }
                    }
                    Console.ReadKey();
                    break;

                case "0":
                    return;

                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nInvalid Choice.");
                    Console.ResetColor();
                    Console.ReadKey();
                    break;
            }
        }
    }

    static void NormalUserMenu(User user)
    {
        while (true)
        {
            Console.Clear();
            string title = @"
 
   _   _                 __  __                  
 | | | |___  ___ _ __   |  \/  | ___ _ __  _   _ 
 | | | / __|/ _ \ '__|  | |\/| |/ _ \ '_ \| | | |
 | |_| \__ \  __/ |     | |  | |  __/ | | | |_| |
  \___/|___/\___|_|     |_|  |_|\___|_| |_|\__,_|
                                                
 ";
            Console.WriteLine(title);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.ResetColor();
            Console.WriteLine("________________________________________________");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("1. View My Reservations");
            Console.WriteLine("2. Request Reservation");
            Console.WriteLine("3. Request Cancellation");
            Console.WriteLine("0. Logout");
            Console.ResetColor();
            Console.WriteLine("________________________________________________");
            Console.WriteLine();

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    _reservationService.PrintUserReservations(user.Id);
                    Console.ReadKey();
                    break;

                case "2":
                    _roomService.PrintAllRooms();
                    Console.Write("\nRoom ID: ");
                    if (!int.TryParse(Console.ReadLine(), out int roomId))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nInvalid Room ID.");
                        Console.ResetColor();
                        Console.ReadKey();
                        break;
                    }

                    Console.Write("\n\nCheck-in (yyyy-MM-dd): ");
                    DateTime checkIn;
                    if (!DateTime.TryParse(Console.ReadLine(), out checkIn))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nInvalid Date Format.");
                        Console.ResetColor();
                        Console.ReadKey();
                        break;
                    }

                    Console.Write("\n\nCheck-out (yyyy-MM-dd): ");
                    DateTime checkOut;
                    if (!DateTime.TryParse(Console.ReadLine(), out checkOut))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nInvalid Date Format.");
                        Console.ResetColor();
                        Console.ReadKey();
                        break;
                    }

                    try
                    {
                        var res = _reservationService.RequestReservation(user.Id, roomId, checkIn, checkOut);
                        Console.ForegroundColor= ConsoleColor.Cyan;
                        Console.WriteLine($"\n\nRequested: Id = {res.Id}, Status = {res.Status}");
                        Console.ResetColor();
                    }
                    catch (Exception ex)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nError: " + ex.Message);
                        Console.ResetColor();
                    }
                    Console.ReadKey();
                    break;

                case "3":
                    _reservationService.PrintUserReservations(user.Id);

                    Console.Write("\nReservation ID To Cancel: ");
                    if (int.TryParse(Console.ReadLine(), out int rid))
                    {
                        try
                        {
                            _reservationService.RequestCancellation(user.Id, rid);
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("\nCancellation Requested.");
                            Console.ResetColor();
                        }
                        catch (Exception ex)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nError: " + ex.Message);
                            Console.ResetColor();
                        }
                    }
                    Console.ReadKey();
                    break;

                case "0":
                    Console.ReadKey();
                    return;

                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nInvalid Choice.");
                    Console.ResetColor();
                    Console.ReadKey();
                    break;
            }
        }
    }

    static void AddRoomFlow()
    {
        Console.Write("\nRoom Number: ");
        string roomNumber = Console.ReadLine()!;

        Console.Write("\n\nCapacity: ");
        if (!int.TryParse(Console.ReadLine(), out int capacity))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nInvalid Number."); 
            Console.ResetColor();
            Console.ReadKey(); 
            return;
        }

        Console.Write("\n\nPrice Per Night: ");
        if (!int.TryParse(Console.ReadLine(), out int price))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nInvalid Price.");
            Console.ResetColor();
            Console.ReadKey();
            return;
        }

        Console.Write("\n\nDescription: ");
        string desc = Console.ReadLine()!;

        Console.Write("\n\nHas WiFi? (true/false): ");
        if (!bool.TryParse(Console.ReadLine(), out bool wifi))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nInvalid Input.");
            Console.ResetColor();
            Console.ReadKey();
            return;
        }

        Console.Write("\n\nHas AC? (true/false): ");
        if (!bool.TryParse(Console.ReadLine(), out bool ac))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nInvalid Input.");
            Console.ResetColor();
            Console.ReadKey();
            return;
        }

        try
        {
            _roomService.CreateRoom(roomNumber, capacity, price, desc, wifi, ac);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nRoom Added Successfully.");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nError: " + ex.Message);
            Console.ResetColor();
        }
        Console.ReadKey();
    }

    static void CreateReservationForUser()
    {
        _userService.PrintAllUsers();
        Console.Write("\n\nUser ID: ");
        if (!int.TryParse(Console.ReadLine(), out int uid))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nInvalid User ID.");
            Console.ResetColor();
            Console.ReadKey();
            return;
        }

        _roomService.PrintAllRooms();
        Console.Write("\n\nRoom ID: ");
        if (!int.TryParse(Console.ReadLine(), out int rid))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nInvalid Room ID.");
            Console.ResetColor();
            Console.ReadKey();
            return;
        }

        Console.Write("\n\nCheck-In (yyyy-MM-dd): ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime ci))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nInvalid Date.");
            Console.ResetColor();
            Console.ReadKey();
            return;
        }

        Console.Write("\n\nCheck-Out (yyyy-MM-dd): ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime co))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nInvalid Date.");
            Console.ResetColor();
            Console.ReadKey();
            return;
        }

        try
        {
            var res = _reservationService.RequestReservation(uid, rid, ci, co);
            Console.WriteLine($"\nRequested: Id = {res.Id}, Status = {res.Status}");
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nError: " + ex.Message);
            Console.ResetColor();
        }
        Console.ReadKey();
    }
}