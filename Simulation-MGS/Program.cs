using System;

class MGsQueue
{
    static void Main()
    {
        Console.WriteLine("=== M/G/s Queue Model Simulation ===\n");

        // ===== Input Section =====
        Console.Write("Enter input type for arrival (rate/mean): ");
        string arrivalType = Console.ReadLine().Trim().ToLower();

        Console.Write("Enter arrival value: ");
        double arrivalValue = double.Parse(Console.ReadLine());

        Console.Write("Enter time unit (hour/min/sec): ");
        string timeUnit = Console.ReadLine().Trim().ToLower();

        // Convert arrival rate to per second
        double lambda = ConvertToRate(arrivalType, arrivalValue, timeUnit);

        // ===== Service Input =====
        Console.Write("Enter input type for service (rate/mean): ");
        string serviceType = Console.ReadLine().Trim().ToLower();

        Console.Write("Enter service value: ");
        double serviceValue = double.Parse(Console.ReadLine());

        double mu = ConvertToRate(serviceType, serviceValue, timeUnit);

        // ===== Distribution Selection =====
        Console.Write("Enter service time distribution (uniform/normal/gamma): ");
        string dist = Console.ReadLine().Trim().ToLower();

        double sigma = 0.0;
        if (dist == "uniform")
        {
            Console.Write("Enter min service time: ");
            double min = double.Parse(Console.ReadLine());
            Console.Write("Enter max service time: ");
            double max = double.Parse(Console.ReadLine());

            // mean = (a + b) / 2, std = (b - a) / sqrt(12)
            double mean = (min + max) / 2.0;
            sigma = (max - min) / Math.Sqrt(12);
            mu = 1.0 / mean;
        }
        else if (dist == "normal")
        {
            Console.Write("Enter standard deviation of service time: ");
            sigma = double.Parse(Console.ReadLine());
        }
        else if (dist == "gamma")
        {
            Console.Write("Enter shape parameter (k): ");
            double k = double.Parse(Console.ReadLine());
            Console.Write("Enter scale parameter (θ): ");
            double theta = double.Parse(Console.ReadLine());

            double mean = k * theta;
            sigma = Math.Sqrt(k) * theta;
            mu = 1.0 / mean;
        }
        else
        {
            Console.WriteLine("Invalid distribution type.");
            return;
        }

        // ===== Number of Servers =====
        Console.Write("Enter number of servers: ");
        int s = int.Parse(Console.ReadLine());

        // ===== Calculations =====
        double Cs2 = Math.Pow(sigma * mu, 2);
        double rho = lambda / (s * mu);

        if (rho >= 1)
        {
            Console.WriteLine("\n⚠️ System is unstable (ρ ≥ 1).");
            return;
        }

        double P0 = CalculateP0(lambda, mu, s);
        double Pw = (Math.Pow(s * rho, s) / Factorial(s)) * (1 / (1 - rho)) * P0;

        // Allen–Cunneen approximation for M/G/s
        double Lq = ((Cs2 + 1) / 2) * ((Pw * rho) / (1 - rho));
        double Ls = Lq + (lambda / mu);
        double Wq = Lq / lambda;
        double Ws = Wq + (1 / mu);

        // ===== Output =====
        Console.WriteLine("\n=== RESULTS ===");
        Console.WriteLine($"λ (Arrival Rate): {lambda:E3} per second");
        Console.WriteLine($"μ (Service Rate): {mu:E3} per second");
        Console.WriteLine($"ρ (Traffic Intensity): {rho:F4}");
        Console.WriteLine($"Cs² (Coeff. of Variation): {Cs2:F4}");
        Console.WriteLine($"P₀ (Idle Probability): {P0:F6}");
        Console.WriteLine($"Lq (Avg queue length): {Lq:F4}");
        Console.WriteLine($"Ls (Avg system length): {Ls:F4}");
        Console.WriteLine($"Wq (Avg waiting time in queue): {FormatTime(Wq)}");
        Console.WriteLine($"Ws (Avg time in system): {FormatTime(Ws)}");

        Console.WriteLine("\n=== Simulation Complete ===");
    }

    // ===== Helper Functions =====
    static double ConvertToRate(string type, double value, string unit)
    {
        double seconds = 1.0;
        if (unit == "hour") seconds = 3600.0;
        else if (unit == "min" || unit == "minute") seconds = 60.0;

        if (type == "rate")
            return value / seconds;
        else
            return 1.0 / (value * seconds);
    }

    static double Factorial(int n)
    {
        double res = 1;
        for (int i = 2; i <= n; i++)
            res *= i;
        return res;
    }

    static double CalculateP0(double lambda, double mu, int s)
    {
        double rho = lambda / (s * mu);
        double sum = 0.0;
        for (int n = 0; n < s; n++)
            sum += Math.Pow(lambda / mu, n) / Factorial(n);


        double last = Math.Pow(lambda / mu, s) / (Factorial(s) * (1 - rho));
        return 1 / (sum + last);
    }

    static string FormatTime(double seconds)
    {
        if (seconds < 60)
            return $"{seconds:F2} sec";
        else if (seconds < 3600)
            return $"{seconds / 60:F2} min";
        else
            return $"{seconds / 3600:F2} hr";
    }
}
