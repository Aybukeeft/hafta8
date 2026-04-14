using System;

class Sekil
{
    public double Genislik { get; set; }
    public double Yukseklik { get; set; }

    public virtual double Alan()
    {
        return 0;
    }
}

class Dikdortgen : Sekil
{
    public override double Alan()
    {
        return Genislik * Yukseklik;
    }
}

class Kare : Sekil
{
    public override double Alan()
    {
        return Genislik * Genislik;
    }
}

class Ucgen : Sekil
{
    public override double Alan()
    {
        return (Genislik * Yukseklik) / 2;
    }
}

class Program
{
    static void Main()
    {
        Sekil d = new Dikdortgen() { Genislik = 5, Yukseklik = 10 };
        Sekil k = new Kare() { Genislik = 4 };
        Sekil u = new Ucgen() { Genislik = 6, Yukseklik = 8 };

        Console.WriteLine("Dikdörtgen Alan: " + d.Alan());
        Console.WriteLine("Kare Alan: " + k.Alan());
        Console.WriteLine("Üçgen Alan: " + u.Alan());
    }
}