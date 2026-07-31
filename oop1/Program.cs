using System;

namespace MovieTicketBooking
{
    /* 
     * =========================================================================
     * PART 01: Theoretical Questions
     * =========================================================================
     * 
     * Q1: Explain with code example how class and struct behave differently.
     * Answer: A class is a reference type (stored on the heap), while a struct is a value type 
     * (stored on the stack). When you assign a class instance to another variable, 
     * both point to the same memory address. For a struct, a copy is created.
     * Example: 
     *   MyClass obj1 = new MyClass(); // Reference type
     *   MyStruct val1 = new MyStruct(); // Value type
     * 
     * Q2: Explain the difference between public and private access modifiers.
     * Answer: 'public' allows access from any code in the same assembly or another. 
     * 'private' restricts access only to the class/struct where it is defined.
     * 
     * Q3: Describe the steps to create and use a class library in Visual Studio.
     * Answer: 1. File > New > Project > Class Library. 2. Write your logic. 
     * 3. Build the project to get the .dll file. 4. In your main project, 
     * right-click 'References' or 'Dependencies' > Add Reference > select the .dll.
     * 
     * Q4: What is a class library? Why do we use class libraries?
     * Answer: It's a collection of types (classes, structs) that can be reused 
     * across multiple applications. We use them for code reusability, 
     * organization, and to separate logic from the presentation layer.
     * =========================================================================
     */

    // 1. تعريف أنواع التذاكر (Enum is ideal for fixed categories)
    public enum TicketType { Standard, VIP, IMAX }

    // 2. تعريف موقع المقعد (Struct is ideal for simple data structures like points/coordinates)
    public struct SeatLocation
    {
        public char Row;
        public int Number;

        public SeatLocation(char row, int number)
        {
            Row = row;
            Number = number;
        }

        public override string ToString() => $"{Row}{Number}";
    }

    // 3. تعريف فئة التذكرة (Ticket)
    public class Ticket
    {
        public string MovieName; // Public requirement
        public TicketType Type;  // Public requirement
        public SeatLocation Seat; // Public requirement
        private double Price;    // Private requirement

        // Constructor 1: لجميع البيانات
        public Ticket(string movieName, TicketType type, SeatLocation seat, double price)
        {
            MovieName = movieName;
            Type = type;
            Seat = seat;
            Price = price;
        }

        // Constructor 2: للبيانات الافتراضية (Uses 'this' to call the first constructor to avoid repeated logic)
        public Ticket(string movieName) : this(movieName, TicketType.Standard, new SeatLocation('A', 1), 50.0) { }

        // M1: CalcTotal() — returns total after tax (Price remains unchanged)
        public double CalcTotal(double taxPercent)
        {
            return Price + (Price * (taxPercent / 100));
        }

        // M2: ApplyDiscount() — deducts from Price if valid
        public void ApplyDiscount(double discountAmount)
        {
            if (discountAmount > 0 && discountAmount <= Price)
            {
                Price -= discountAmount;
                discountAmount = 0;
            }
        }

        // M3: PrintTicket() — prints details
        public void PrintTicket()
        {
            Console.WriteLine($"Movie: {MovieName}");
            Console.WriteLine($"Type: {Type}");
            Console.WriteLine($"Seat: {Seat}");
            Console.WriteLine($"Price: {Price:F2}");
        }
    }

    // 4. تطبيق الكونسول
    class Program
    {
        static void Main(string[] args)
        {
            // قراءة البيانات من المستخدم
            Console.Write("Enter Movie Name: ");
            string movie = Console.ReadLine();

            Console.Write("Enter Ticket Type (0=Standard, 1=VIP, 2=IMAX): ");
            TicketType type = (TicketType)int.Parse(Console.ReadLine());

            Console.Write("Enter Seat Row (A, B, C...): ");
            char row = char.Parse(Console.ReadLine().ToUpper());

            Console.Write("Enter Seat Number: ");
            int num = int.Parse(Console.ReadLine());

            Console.Write("Enter Price: ");
            double price = double.Parse(Console.ReadLine());

            Console.Write("Enter Discount Amount: ");
            double discount = double.Parse(Console.ReadLine());

            // إنشاء التذكرة
            Ticket myTicket = new Ticket(movie, type, new SeatLocation(row, num), price);

            // الطباعة
            Console.WriteLine("\n===== Ticket Info =====");
            myTicket.PrintTicket();
            Console.WriteLine($"Total (14% tax) : {myTicket.CalcTotal(14):F2}");

            // تطبيق الخصم
            myTicket.ApplyDiscount(discount);

            Console.WriteLine("\n===== After Discount =====");
            myTicket.PrintTicket();
            Console.WriteLine($"Total (14% tax) : {myTicket.CalcTotal(14):F2}");
        }
    }
}