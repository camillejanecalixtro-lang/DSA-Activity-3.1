using System;

class Program
{
    static void Main()
    {
        //Bianca Camille Velasco
        int[] scores = new int[10];

        for (int i = 0; i < scores.Length; i++)
        {
            Console.Write($"Enter score {i + 1}: ");
            scores[i] = Convert.ToInt32(Console.ReadLine());
        }

        Console.Write("\nScores: ");
        foreach (int score in scores)
        {
            Console.Write(score + " ");
        }

        int sum = 0;
        foreach (int score in scores)
        {
            sum += score;
        }

        double average = (double)sum / scores.Length;

        string remark;
        if (average >= 4.5)
            remark = "Excellent";
        else if (average >= 3)
            remark = "Good";
        else if (average >= 2)
            remark = "Fair";
        else
            remark = "Poor";

        Console.WriteLine($"\nAverage score is {average:0.##}");
        Console.WriteLine($"Remark: {remark}");
    }
}
