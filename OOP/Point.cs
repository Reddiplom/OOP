using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Point
{
    public double X { get; set; }
    public double Y { get; set; }
    public Point(double x, double y)
    {
        X = x;
        Y = y;
    }
    public Point(double x)
    {
        X = x;
        Y = 0;
    }
    public void Distance(Point otherPoint)
    {
        double distance = Math.Sqrt(Math.Pow(X - otherPoint.X, 2) + Math.Pow(Y - otherPoint.Y, 2));
        double roundeddistance = Math.Round(distance, 2);
        Console.WriteLine($"Расстояние между двумя точками: {roundeddistance}");
    }
}


class Program
{
    static void Main()
    {
        Point Point1 = new Point(3, 4);
        Point Point2 = new Point(7.8);
        Console.WriteLine($"Первая точка: {Point1.X} , {Point1.Y}");
        Point2.Distance(Point1);
    }
}
