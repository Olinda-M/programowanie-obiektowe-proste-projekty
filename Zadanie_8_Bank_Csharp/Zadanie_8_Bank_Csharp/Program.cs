using System;

namespace Zadanie_8_Bank_Csharp
{
    class Program
    {
        static void Main(string[] args)
        {
            Osoba Aleksandra = new Osoba();
            Konto Oszczednosciowe = new Konto("123", 3000.04);
            Konto Glowne = new Konto("456", 22.44);
            Aleksandra.DodajKonto(Glowne);
            Aleksandra.DodajKonto(Oszczednosciowe);

            WaznaOsoba Marek = new WaznaOsoba();
            Konto Osobiste = new Konto("100", 345.29);
            Marek.DodajKonto(Osobiste);
            
            Firma LBPro = new Firma();
            Konto Firmowe = new Konto("222", 18435.00);
            Konto Inwestycyjne = new Konto("223", 44022.45);
            LBPro.DodajKonto(Firmowe);
            LBPro.DodajKonto(Inwestycyjne);

            DuzaFirma ZUS = new DuzaFirma();
            Konto Rentowe = new Konto("333", 1000000.00);
            ZUS.DodajKonto(Rentowe);

            Bank BPS = new Bank();
            BPS.DodajKlienta(Aleksandra);
            BPS.DodajKlienta(Marek);
            BPS.DodajKlienta(LBPro);
            BPS.DodajKlienta(ZUS);

            double sumaFirm = 0;
            double sumaOsob = 0;
            double sumaWaznychOsob = 0;
            double sumaDuzychFirm = 0;

            foreach (Klient k in BPS.GetKlient())
            {
                foreach (Konto ko in k.GetKonta())
                {
                    if (k.GetType() == typeof(Firma))
                        sumaFirm += ko.GetSaldo();  
                    else if (k.GetType() == typeof(Osoba))
                        sumaOsob += ko.GetSaldo();
                    else if (k.GetType() == typeof(WaznaOsoba))
                        sumaWaznychOsob += ko.GetSaldo();
                    else if (k.GetType() == typeof(DuzaFirma))
                        sumaDuzychFirm += ko.GetSaldo();
                }
            }
                
            Console.WriteLine($"Suma firm w zl: {sumaFirm}");
            Console.WriteLine($"Suma osob fizycznych w zl: {sumaOsob+sumaWaznychOsob}");
            Console.WriteLine($"Suma duzy firm i waznych osob w zl: {sumaDuzychFirm+sumaWaznychOsob}");
            Console.WriteLine($"Suma zwyklych osob w zl: {sumaOsob}");
        }
    }
}
