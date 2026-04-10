namespace ConsoleApp11
{
    internal class Program
    {
        #region Part 01 - Q1: Class vs Struct
        // Class: Reference Type (Like a shared link).
        // Struct: Value Type (Like a separate copy).

        //class MyClass { public int x; }
        //struct MyStruct { public int x; }
        //#endregion
        //static void Main(string[] args) { 




        #region Part 01 - Q2: Access Modifiers
        // Public: Can be used anywhere (outside the class).
        // Private: Can only be used inside its own class.

        //class User
        //{
        //    public string Name;    
        //    private string Password; 
        //}
        #endregion

        #region Part 01 - Q3 & Q4: Class Library
        // What: A project that has no Main and saves code as a .dll file.
        // Why: To reuse code in many different projects.

        // Steps:
        // 1. Create a "Class Library" project in Visual Studio.
        // 2. Write your classes.
        // 3. Build the project.
        // 4. Add the .dll as a "Reference" in your main project.
        #endregion

        #region Part 02

        
        //public enum TicketType { Standard, VIP, IMAX }

       
        //public struct Seat
        //{
        //    public char Row;
        //    public int Number;
        //    public Seat(char r, int n) { Row = r; Number = n; }
        //}

       
        //public class Ticket
        //{
        //    public string MovieName;
        //    public TicketType Type;
        //    public Seat Seat;
        //    private double Price;

        //    public Ticket(string name) : this(name, TicketType.Standard, new Seat('A', 1), 50) { }

           
        //    public Ticket(string name, TicketType type, Seat seat, double price)
        //    {
        //        MovieName = name;
        //        Type = type;
        //        Seat = seat;
        //        Price = price;
        //    }

        //    public double CalcTotal(double tax)
        //    {
        //        return Price + (Price * tax / 100);
        //    }

        //    public void ApplyDiscount(ref double discount)
        //    {
        //        if (discount > 0 && discount <= Price)
        //        {
        //            Price -= discount;
        //            discount = 0; 
        //        }
        //    }

        //    public void PrintTicket()
        //    {
        //        Console.WriteLine($"Movie: {MovieName} | Type: {Type} | Seat: {Seat.Row}{Seat.Number} | Price: {Price} LE");
        //    }
        }
        #endregion

    }


}
}



