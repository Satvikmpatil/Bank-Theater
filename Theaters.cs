interface ITheater
{
    void Book(int loc);
    void CheckSeats();
    void CancelBooking(int loc);
}

class Theaters : ITheater
{
    private static readonly object _lock = new();
    private static int[] seats = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

    public void Book(int loc)
    {
        lock (_lock)
        {
            try
            {
                if (seats[loc] == 0)
                {
                    seats[loc] = 1;
                    Console.WriteLine($"Seat {loc} booked successfully!");
                }
                else
                {
                    throw new InvalidOperationException($"Seat {loc} is already booked!");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }

    public void CancelBooking(int loc)
    {
        lock (_lock)
        {
            if (seats[loc] == 1)
            {
                seats[loc] = 0;
                Console.WriteLine($"Seat {loc} cancelled!");
            }
            else
            {
                Console.WriteLine($"Seat {loc} was not booked!");
            }
        }
    }

    public void CheckSeats()
    {
        lock (_lock)
        {
            for (int i = 0; i < seats.Length; i++)
            {
                Console.WriteLine($"Seat {i}: {(seats[i] == 1 ? "Booked" : "Available")}");
            }
        }
    }
}

class Per
{
    public static void Main(String[] args)
    {
        Theaters theater = new Theaters();

        Thread t1 = new Thread(() => theater.Book(0));
        Thread t2 = new Thread(() => theater.Book(0));      // Will fail - same seat
        Thread t3 = new Thread(() => theater.Book(3));
        Thread t4 = new Thread(() => theater.CancelBooking(3));

        t1.Start();
        t2.Start();
        t3.Start();
        t4.Start();

        t1.Join();
        t2.Join();
        t3.Join();
        t4.Join();

        Console.WriteLine("\n--- Final Seat Status ---");
        theater.CheckSeats();
    }
}
