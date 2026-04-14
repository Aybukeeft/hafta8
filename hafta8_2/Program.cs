using System;

class Oyuncu
{
    public virtual void Dovus()
    {
        Console.WriteLine("Savaşır.");
    }
}

class DemirYumruk : Oyuncu
{
    public override void Dovus()
    {
        Console.WriteLine("Çok iyi yumruk atar.");
    }
}

class UcanTekme : Oyuncu
{
    public override void Dovus()
    {
        Console.WriteLine("Çok iyi tekme atar.");
    }
}

class Program
{
    static void Main()
    {
        Oyuncu o1 = new DemirYumruk();
        Oyuncu o2 = new UcanTekme();

        o1.Dovus();
        o2.Dovus();
    }
}