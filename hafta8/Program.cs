using System;

using System;

// Temel Sınıf
public class Satranc
{
    public string TasAdi { get; set; }
    public string Renk { get; set; }   
    public string Konum { get; set; }  

    public void BilgiYazdir()
    {
        Console.WriteLine($"Taş: {TasAdi}, Renk: {Renk}, Konum: {Konum}"); 
    }
}


public class Piyon : Satranc { public Piyon() { TasAdi = "Piyon"; } }
public class Kale : Satranc { public Kale() { TasAdi = "Kale"; } }
public class Fil : Satranc { public Fil() { TasAdi = "Fil"; } }
public class Vezir : Satranc { public Vezir() { TasAdi = "Vezir"; } }

