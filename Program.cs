using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS_ERS
{
    class Program
    {
        static void Main(string[] args)
        {
            bool krajPrograma = false;
            while (!krajPrograma)
            {
                Console.WriteLine("Izaberite opciju:");
                Console.WriteLine("1 - Unesi kvar");
                Console.WriteLine("2 - Unesi električne elemente");
                Console.WriteLine("3 - Prikazi kvarove u vremenskom opsegu");
                Console.WriteLine("4 - Izaberi kvar i ažuriraj");
                Console.WriteLine("5 - Napravi dokument");
                Console.WriteLine("6 - Kraj programa");

                int opcija;

                while (!int.TryParse(Console.ReadLine(), out opcija) || opcija < 1 || opcija > 6)
                {
                    Console.WriteLine("Unesi validnu opciju (broj između 1 i 5):");
                }

                switch (opcija)
                {
                    case 1:
                        UnesiKvar();
                        break;
                    case 2:
                        UnesiElektricneElemente();
                        break;
                    case 3:
                        PrikaziKvaroveUVremenskomOpsegu();
                        break;
                    case 4:
                        IzaberiKvarIAzuriraj();
                        break;
                    case 5:
                        //ispisi kvar
                        NapraviDokument();
                        break;
                    case 6:
                        krajPrograma = true;
                        Console.WriteLine("Kraj programa.");
                        break;
                    default:
                        Console.WriteLine("Nepoznata opcija.");
                        break;
                }
            }

            Environment.Exit(0);

            Console.ReadLine();
        }

        static void UnesiKvar()
        {
            Kvar kvar1 = new Kvar();

            Console.Write("Unesi kratak opis kvara: ");
            kvar1.KratakOpis = Console.ReadLine();

            Console.Write("Unesi elektricni element kvara: ");
            kvar1.ElektricniElement = Console.ReadLine();

            Console.Write("Unesi tekstualni opis kvara: ");
            kvar1.OpisKvara = Console.ReadLine();

            Console.WriteLine("Unesi broj akcija:");
            int brojAkcija;

            while (!int.TryParse(Console.ReadLine(), out brojAkcija) || brojAkcija < 0)
            {
                Console.WriteLine("Unesi validan broj akcija (celobrojna vrednost veća od 0):");
            }

            for (int i = 0; i < brojAkcija; i++)
            {
                Console.WriteLine($"Unesi podatke za akciju {i + 1}:");

                Console.WriteLine("Vreme akcije (format: dd/MM/yyyy HH:mm):");
                string vremeAkcijeStr = Console.ReadLine();

                if (DateTime.TryParseExact(vremeAkcijeStr, "dd/MM/yyyy HH:mm", null, System.Globalization.DateTimeStyles.None, out DateTime vremeAkcije))
                {
                    Console.WriteLine("Opis akcije:");
                    string opisAkcije = Console.ReadLine();
                    kvar1.DodajAkciju(vremeAkcije, opisAkcije);
                }
                else
                {
                    Console.WriteLine("Nevalidan format vremena. Molimo vas da unesete u formatu dd/MM/yyyy HH:mm");
                    i--; // Ako unos nije validan, smanjimo i tako da se ponovo unese podatak za ovu akciju
                }
            }
            //Console.WriteLine();
            kvar1.SacuvajUBazu();
        }

        static void UnesiElektricneElemente()
        {
            ElektricniElementi evidencija = new ElektricniElementi();

            int brojElemenata;

            do
            {
                Console.Write("Unesite broj električnih elemenata koje želite dodati: ");
            } while (!int.TryParse(Console.ReadLine(), out brojElemenata) || brojElemenata <= 0);

            for (int i = 0; i < brojElemenata; i++)
            {
                evidencija.UnesiElement();
            }

            Console.WriteLine("Evidencija električnih elemenata:\n");

            evidencija.PrikaziInformacijeOElementima();
            Console.WriteLine();
        }

        static void PrikaziKvaroveUVremenskomOpsegu()
        {
            Console.WriteLine("Unesite početni datum u formatu dd/MM/yyyy HH:mm:");
            string pocetniDatumStr = Console.ReadLine();

            Console.WriteLine("Unesite krajnji datum u formatu dd/MM/yyyy HH:mm:");
            string krajnjiDatumStr = Console.ReadLine();

            if (DateTime.TryParseExact(pocetniDatumStr, "dd/MM/yyyy HH:mm", null, System.Globalization.DateTimeStyles.None, out DateTime pocetniDatum) &&
                DateTime.TryParseExact(krajnjiDatumStr, "dd/MM/yyyy HH:mm", null, System.Globalization.DateTimeStyles.None, out DateTime krajnjiDatum))
            {
                List<Kvar> kvaroviZaPrikaz = Kvar.UcitajSveKvaroveIzBaze();
                Kvar.PrikaziKvaroveUVremenskomOpsegu(kvaroviZaPrikaz, pocetniDatum, krajnjiDatum);
            }
            else
            {
                Console.WriteLine("Nevalidan format datuma.");
            }
        }

        static void IzaberiKvarIAzuriraj()
        {
            List<Kvar> sviKvarovi = Kvar.UcitajSveKvaroveIzBaze();
            Kvar.IzaberiKvar(sviKvarovi);
        }


        static void NapraviDokument()
        {

            /* Kvar noviKvar = Kvar.UnesiPodatke();

             Console.WriteLine("Izaberite tip dokumenta (Excel, PDF, CSV):");
             string unosTipaDokumenta = Console.ReadLine();

             if (Enum.TryParse(unosTipaDokumenta, out Kvar.TipDokumenta tipDokumenta))
             {
                 noviKvar.KreirajDokument("dokument." + tipDokumenta.ToString().ToLower(), tipDokumenta);
                 Console.WriteLine($"Dokument je uspešno kreiran u formatu: {tipDokumenta}");
             }
             else
             {
                 Console.WriteLine("Nepoznat tip dokumenta.");
             }    */
            Kvar noviKvar = Kvar.UnesiPodatke();

            Console.WriteLine("Izaberite tip dokumenta (Excel, PDF, CSV):");
            string unosTipaDokumenta = Console.ReadLine();

            if (Enum.TryParse(unosTipaDokumenta, out Kvar.TipDokumenta tipDokumenta))
            {
                string ekstenzija = string.Empty;

                switch (tipDokumenta)
                {
                    case Kvar.TipDokumenta.Excel:
                        ekstenzija = ".xlsx";
                        break;
                    case Kvar.TipDokumenta.PDF:
                        ekstenzija = ".pdf";
                        break;
                    case Kvar.TipDokumenta.CSV:
                        ekstenzija = ".csv";
                        break;
                    default:
                        Console.WriteLine("Nepoznat tip dokumenta.");
                        return;
                }

                noviKvar.KreirajDokument("dokumentacija" + ekstenzija, tipDokumenta);
                Console.WriteLine($"Dokument je uspešno kreiran: {tipDokumenta}");
            }
            else
            {
                Console.WriteLine("Nepoznat tip dokumenta.");
            }
        }




        /*
        Kvar kvar1 = new Kvar();

        Console.Write("Unesi kratak opis kvara: ");
        kvar1.KratakOpis = Console.ReadLine();

        Console.Write("Unesi elektricni element kvara: ");
        kvar1.ElektricniElement = Console.ReadLine();

        Console.Write("Unesi tekstualni opis kvara: ");
        kvar1.OpisKvara = Console.ReadLine();

        Console.WriteLine("Unesi broj akcija:");
        int brojAkcija;

        while (!int.TryParse(Console.ReadLine(), out brojAkcija) || brojAkcija < 0)
        {
            Console.WriteLine("Unesi validan broj akcija (celobrojna vrednost veća od 0):");
        }

        for (int i = 0; i < brojAkcija; i++)
        {
            Console.WriteLine($"Unesi podatke za akciju {i + 1}:");

            Console.WriteLine("Vreme akcije (format: dd/MM/yyyy HH:mm):");
            string vremeAkcijeStr = Console.ReadLine();

            if (DateTime.TryParseExact(vremeAkcijeStr, "dd/MM/yyyy HH:mm", null, System.Globalization.DateTimeStyles.None, out DateTime vremeAkcije))
            {
                Console.WriteLine("Opis akcije:");
                string opisAkcije = Console.ReadLine();
                kvar1.DodajAkciju(vremeAkcije,opisAkcije);
            }
            else
            {
                Console.WriteLine("Nevalidan format vremena. Molimo vas da unesete u formatu dd/MM/yyyy HH:mm");
                i--; // Ako unos nije validan, smanjimo i tako da se ponovo unese podatak za ovu akciju
            }
        }

        Console.WriteLine("Podaci o kvaru:");
        Console.WriteLine($"ID kvara: {kvar1.IdKvara}");
        Console.WriteLine($"Vreme kreiranja: {kvar1.VremeKreiranja}");
        Console.WriteLine($"Status: {kvar1.Status}");
        Console.WriteLine($"Kratak opis: {kvar1.KratakOpis}");
        Console.WriteLine($"Električni element: {kvar1.ElektricniElement}");
        Console.WriteLine($"Opis kvara: {kvar1.OpisKvara}");

        Console.WriteLine("Izvršene akcije:");
        foreach (var akcija in kvar1.IzvrseneAkcije)
        {
            Console.WriteLine($"- Vreme: {akcija.VremeAkcije}, Opis: {akcija.OpisAkcije}");
        }

        Console.WriteLine();
        kvar1.SacuvajUBazu();
        //Console.ReadLine();


        //elektricni elementi

        ElektricniElementi evidencija = new ElektricniElementi();

        int brojElemenata;

        do
        {
            Console.Write("Unesite broj električnih elemenata koje želite dodati: ");
        } while (!int.TryParse(Console.ReadLine(), out brojElemenata) || brojElemenata <= 0);

        for (int i = 0; i < brojElemenata; i++)
        {
            evidencija.UnesiElement();
        }

        // Prikaz informacija o električnim elementima
        Console.WriteLine("Evidencija električnih elemenata:\n");


        evidencija.PrikaziInformacijeOElementima();
        Console.WriteLine();

        //Console.ReadLine();

        //lista kvarova-prikaz

        Console.WriteLine("Unesite početni datum u formatu dd/MM/yyyy HH:mm:");
        string pocetniDatumStr = Console.ReadLine();

        Console.WriteLine("Unesite krajnji datum u formatu dd/MM/yyyy HH:mm:");
        string krajnjiDatumStr = Console.ReadLine();

        if (DateTime.TryParseExact(pocetniDatumStr, "dd/MM/yyyy HH:mm", null, System.Globalization.DateTimeStyles.None, out DateTime pocetniDatum) &&
            DateTime.TryParseExact(krajnjiDatumStr, "dd/MM/yyyy HH:mm", null, System.Globalization.DateTimeStyles.None, out DateTime krajnjiDatum))
        {
            List<Kvar> kvaroviZaPrikaz = Kvar.UcitajSveKvaroveIzBaze();
            Kvar.PrikaziKvaroveUVremenskomOpsegu(kvaroviZaPrikaz, pocetniDatum, krajnjiDatum);
        }
        else
        {
            Console.WriteLine("Nevalidan format datuma.");
        }


        //izaberi kvar i azuriraj po potrebi(ukoliko nije "zatvoren")

        //ucitaj sve kvarove iz baze
        List<Kvar> sviKvarovi = Kvar.UcitajSveKvaroveIzBaze();
        //pozovi metodu za izbor i ažuriranje kvara
        Kvar.IzaberiKvar(sviKvarovi);

        Console.ReadLine();
        */

        //static void Main(string[] args)



    }
}
