#region Part 1 

#region Q1
// What is abstraction in OOP? 
// Abstraction is the process of exposing only what the user need and hiding how it is implemented.

// How is it different from encapsulation?
// Abstraction is about hiding the implementation details and showing only the functionality to the user
// while encapsulation is about hiding the data and properties

// Give a real-world example 

// Real-world example: A Car
// - Abstraction  → The driver uses Start(), Accelerate(), Brake() without knowing HOW the engine works.
// - Encapsulation → The engine's internal state (fuel level, RPM) is protected and only changed through controlled methods.

// ABSTRACTION example
// Car / Electric car / Vehicle 

//using G_NET_12_OOP06.Part1;

//Vehicle vehicle1 = new Car();
//Vehicle vehicle2 = new ElectricCar();
//vehicle1.Start();
//vehicle2.Start();
//vehicle1.Stop();
//vehicle2.Stop();

//Console.WriteLine();

// ENCAPSULATION example
// Protects internal state and exposes it only through properties/methods.
// BankAccount

//BankAccount account = new BankAccount();
//account.Deposit(1000);
//account.Withdraw(200);
//Console.WriteLine($"Balance: {account.GetBalance()}");


#endregion
#region Q2

// Abstract class vs Interface
// Abstract class:
// "What you are" -> defines identity & shared behavior.
// Can have fields, constructors, and implemented methods.
// Supports single inheritance.
// Represents an "is-a" relationship (e.g., Car is a Vehicle).
// Tight coupling between base and derived classes.

// Interface:
// "What you can do" -> defines capabilities.
// Cannot have fields or constructors, only method signatures.
// Supports multiple inheritance.
// Represents a "can-do" relationship (e.g., Car can Drive).
// Looser coupling, as classes can implement multiple interfaces without being tightly bound to a specific implementation.

#endregion
#region Q3

// a
// No, Abstraction can not be instantiated directly.

// b 
// - PowerConsumption() is abstract because it must be implemented by all derived classes to provide specific power consumption values.
// - Status() is virtual because it provides a default implementation that can be overridden by derived classes if needed.
// - Label() is concrete because it provides a complete implementation that can be used as-is by all derived classes.

// c 
// It will return "Standby" because Toaster does not override the Status() method, so it uses the default implementation provided by the Appliance class.

#endregion
#region Q4

// A partial class allow you to splite a class into multiple classes (Multiple files) - and the compiler will combine them into a single class at compile time.
// Benefits of using partial classes:
// 1. Code Organization & Team Collaboration:
// 2. Code Generation & no need to repeate code
// 



//b) 
// A partial method is declared in one part of a partial class and optionally implemented in another part..
// If the implementation is not provided, the code will still compile without any errors.

//c)
// An extension method lets you add new methods to an existing type without modifying its source code, without inheritance, and without recompiling.

// Three rules for writing an extension method:
// 1. Must be defined in a static class.
// 2. The method itself must be static.
// 3. The first parameter must specify the type being extended, and it must be preceded by the 'this' keyword.


//d) 
// It will print:
// Log: result = 20
// $20.00

#endregion

#endregion
#region Part 2

using G_NET_12_OOP06.TicketBookingSystem;

Cinema cinema = new Cinema("Grand Cinema");
cinema.OpenCinema();

StandardTicket std = new StandardTicket("Inception", 80, new SeatLocation('A', 5));
VIPTicket vip = new VIPTicket("Avengers", 200, true);
IMAXTicket imax = new IMAXTicket("Dune", 100, true);

std.Book();
vip.Book();
imax.Book();
cinema.AddTicket(std);
cinema.AddTicket(vip);
cinema.AddTicket(imax);
Console.WriteLine();
cinema.PrintAllTickets();


Console.WriteLine();
Console.WriteLine("--- Polymorphism: Final Price per Ticket ---");
Ticket[] tickets = { std, vip, imax };
foreach (Ticket ticket in tickets)
{
    Console.WriteLine($"{ticket.GetType().Name} => Final Price: {ticket.CalculateFinalPrice():F2}");
}
//Console.WriteLine();
//Console.WriteLine("--- Extension Method: Receipt ---");
//Console.WriteLine(vip.GenerateReceipt());

Console.WriteLine();
Console.WriteLine("--- Extension Method: Total Revenue ---");
Console.WriteLine($"Total Revenue: {tickets.TotalRevenue():F2}");
Console.WriteLine();
cinema.CloseCinema();

#endregion
