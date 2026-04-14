using System;

abstract class Sekil
{
    public abstract double Alan();
}

class Daire : Sekil
{
    public double YariCap { get; set; }

    public override double Alan()
    {
        return Math.PI * YariCap * YariCap;
    }
}

class Dikdortgen : Sekil
{
    public double Genislik { get; set; }
    public double Yukseklik { get; set; }

    public override double Alan()
    {
        return Genislik * Yukseklik;
    }
}

class Program
{
    static void Main()
    {
        Sekil d = new Daire() { YariCap = 3 };
        Sekil r = new Dikdortgen() { Genislik = 4, Yukseklik = 5 };

        Console.WriteLine("Daire Alan: " + d.Alan());
        Console.WriteLine("Dikdörtgen Alan: " + r.Alan());
    }
}