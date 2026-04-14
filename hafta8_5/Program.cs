using System;

interface ISekil
{
    double Alan();
}

class Daire : ISekil
{
    public double YariCap { get; set; }

    public double Alan()
    {
        return Math.PI * YariCap * YariCap;
    }
}

class Dikdortgen : ISekil
{
    public double Genislik { get; set; }
    public double Yukseklik { get; set; }

    public double Alan()
    {
        return Genislik * Yukseklik;
    }
}

class Program
{
    static void Main()
    {
        ISekil d = new Daire() { YariCap = 3 };
        ISekil r = new Dikdortgen() { Genislik = 4, Yukseklik = 5 };

        Console.WriteLine("Daire Alan: " + d.Alan());
        Console.WriteLine("Dikdörtgen Alan: " + r.Alan());
    }
}