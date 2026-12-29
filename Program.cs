namespace DotnetWorks;

class Program
{
    // fcfs deadline scheduling o algo
    static void Main()
    {
        int n = 0;

        double average_turn_around_time = 0.0;
        double average_waiting_time = 0.0;

        Console.Write("Enter Number of Process: ");
        if (int.TryParse(Console.ReadLine(), out int num))
        {
            n = num;
        }

        if (n <= 0)
        {
            Console.WriteLine("Enter a positive Number: ");
            return;
        }
        double[] waitingTime = new double[n];
        double[] burstTime = new double[n];
        double[] turnAroundTime = new double[n];

        // store the burst time entered by the user.
        // Instead of continue, loop until valid:
        for (var i = 0; i < n; ++i)
        {
            double correct;
            do
            {
                Console.Write($"BurstTime : {i + 1} -> ");
                if (!double.TryParse(Console.ReadLine(), out correct) || correct < 0)
                {
                    Console.WriteLine("Enter a correct number");
                    correct = -1;
                }
            } while (correct < 0);
            burstTime[i] = correct;
        }
        waitingTime[0] = 0; // init the wt with a zero in zero index.
        // calculate waiting time.
        for (var i = 1; i < n; ++i) // since index 0 is at 0, we start from 1 to 4
        {
            waitingTime[i] = waitingTime[i - 1] + burstTime[i - 1];
        }

        // calculate the turn around time.
        for (var i = 0; i < n; ++i)
        {
            turnAroundTime[i] = waitingTime[i] + burstTime[i];
            average_turn_around_time += turnAroundTime[i]; // store the values of each turnaroundtime
            average_waiting_time += waitingTime[i]; // same for waiting time
        }



        Console.WriteLine("Process\t  BurstTime\tWaitingTime\tTurnAroundTime");
        for (var i = 0; i < n; ++i)
        {
            Console.WriteLine(i + "\t\t" + burstTime[i] + "\t\t" + waitingTime[i] + "\t\t" + turnAroundTime[i]);
        }

        Console.WriteLine("Total TurnAroundTime : " + average_turn_around_time);
        Console.WriteLine("Total WaitingTime : " + average_waiting_time);
        Console.WriteLine("Average TurnAroundTime is : " + (average_turn_around_time / n));
        Console.WriteLine("Average WaitingTime is : " + average_waiting_time / n);


    }
}
