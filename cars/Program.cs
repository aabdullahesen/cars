using System;

enum Marka
{
    Honda, Mazda, Ford, Mercedes, Renault, Toyo,
    Lamborghini, Ferrari, Volvo
}

enum Vites
{
    Manuel, Otomatik, YariOtomatik
}

enum Renk
{
    Kirmizi, Beyaz, Siyah, Turuncu, Yesil, Mavi, Mor
}

class Arac
{
    public Marka Marka;
    public Vites Vites;
    public Renk Renk;
    protected double MotorHacmi;
    public bool Ceker4;

    protected string VarMi(bool deger)
    {
        return deger ? "Var" : "Yok";
    }
}

class Otomobil : Arac
{
    public int KapiSayisi;
    public string Model;
    public bool ParkSensoru;

    public Otomobil(
        Marka marka,
        Vites vites,
        Renk renk,
        double motorHacmi,
        bool ceker4,
        int kapiSayisi,
        string model,
        bool parkSensoru
    )
    {

        Marka = marka;
        Vites = vites;
        Renk = renk;
        MotorHacmi = motorHacmi;
        Ceker4 = ceker4;


        KapiSayisi = kapiSayisi;
        Model = model;
        ParkSensoru = parkSensoru;
    }

    public void BilgiYaz()
    {
        Console.WriteLine("CARS");
        Console.WriteLine($"Marka         : {Marka}");
        Console.WriteLine($"Model         : {Model}");
        Console.WriteLine($"Vites         : {Vites}");
        Console.WriteLine($"Renk          : {Renk}");
        Console.WriteLine($"Motor Hacmi   : {MotorHacmi} L");
        Console.WriteLine($"Kapı Sayısı   : {KapiSayisi}");
        Console.WriteLine($"4x4           : {VarMi(Ceker4)}");
        Console.WriteLine($"Park Sensörü  : {VarMi(ParkSensoru)}");
    }
}

class Ticari : Arac
{
    public double TasimaKapasitesi;
    public int YolcuKapasitesi;

    public Ticari(
        Marka marka,
        Vites vites,
        Renk renk,
        double motorHacmi,
        bool ceker4,
        double tasimaKapasitesi,
        int yolcuKapasitesi
    )
    {

        Marka = marka;
        Vites = vites;
        Renk = renk;
        MotorHacmi = motorHacmi;
        Ceker4 = ceker4;


        TasimaKapasitesi = tasimaKapasitesi;
        YolcuKapasitesi = yolcuKapasitesi;
    }

    public void BilgiYaz()
    {
        Console.WriteLine("TİCARİ CARS");
        Console.WriteLine($"Marka              : {Marka}");
        Console.WriteLine($"Vites              : {Vites}");
        Console.WriteLine($"Renk               : {Renk}");
        Console.WriteLine($"Motor Hacmi        : {MotorHacmi} L");
        Console.WriteLine($"4x4                : {VarMi(Ceker4)}");
        Console.WriteLine($"Taşıma Kapasitesi  : {TasimaKapasitesi} kg");
        Console.WriteLine($"Yolcu Kapasitesi   : {YolcuKapasitesi}");
    }
}

class Program
{
    static void Main()
    {
        Otomobil oto = new Otomobil(
            Marka.Mercedes,
            Vites.Otomatik,
            Renk.Siyah,
            2.0,
            true,
            4,
            "C200",
            true
        );

        Ticari ticari = new Ticari(
            Marka.Volvo,
            Vites.Manuel,
            Renk.Beyaz,
            3.0,
            false,
            5000,
            2
        );
        oto.BilgiYaz();
        Console.WriteLine();
        ticari.BilgiYaz();
    }
}
