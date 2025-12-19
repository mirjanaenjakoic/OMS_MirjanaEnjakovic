using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using ClosedXML.Excel;

namespace OMS_ERS
{
    public class Kvar : KvarI
    {
        public string IdKvara { get; private set; }
        public DateTime VremeKreiranja { get; private set; }
        public string Status { get; private set; }

        //za dokumentaciju
        public string NaponskiNivo { get; private set; }

        //

        public string KratakOpis { get; set; }
        public string ElektricniElement { get; set; }
        public string OpisKvara { get; set; }
        public List<Akcija> IzvrseneAkcije { get; private set; }

        public Kvar()
        {
            IdKvara = GenerisiIdKvara();
            VremeKreiranja = DateTime.Now;
            Status = "Nepotvrđen";

            IzvrseneAkcije = new List<Akcija>();
        }

        private string GenerisiIdKvara()
        {
            XDocument xmlDoc = XDocument.Load("kvarovi.xml");
            int redniBrojKvara = xmlDoc.Descendants("Kvar").Count() + 1;

            string datumVremeFormat = DateTime.Now.ToString("yyyyMMddhhmmss");
            return $"{datumVremeFormat}_{ElektricniElement}_{redniBrojKvara:D3}";
        }

        public void DodajAkciju(DateTime vremeAkcije, string opisAkcije)
        {
            var akcija = new Akcija(DateTime.Now, opisAkcije);
            IzvrseneAkcije.Add((akcija));

            if (Status == "Nepotvrđen")
            {
                PostaviStatus("U popravci");
            }
        }

        public void PostaviStatus(string noviStatus)
        {
            if (ProveriValidnostStatusa(noviStatus))
            {
                Status = noviStatus;
            }
            else
            {
                Console.WriteLine("Nevalidan status.");
            }
        }

        private static bool ProveriValidnostStatusa(string noviStatus)
        {
            string[] dozvoljeniStatusi = { "Nepotvrđen", "U popravci", "Testiranje", "Zatvoreno" };
            return dozvoljeniStatusi.Contains(noviStatus);
        }

        public class Akcija
        {
            public DateTime VremeAkcije { get; private set; }
            public string OpisAkcije { get; private set; }

            public Akcija(DateTime vremeAkcije, string opisAkcije)
            {
                VremeAkcije = vremeAkcije;
                OpisAkcije = opisAkcije;
            }
        }
        public void SacuvajUBazu()
        {
            XDocument xmlDoc = XDocument.Load("kvarovi.xml");

            XElement kvarElement = new XElement("Kvar",
                new XElement("IdKvara", IdKvara),
                new XElement("VremeKreiranja", VremeKreiranja),
                new XElement("Status", Status),
                new XElement("KratakOpis", KratakOpis),
                new XElement("ElektricniElement", ElektricniElement),
                new XElement("OpisKvara", OpisKvara),
                new XElement("IzvrseneAkcije",
                    IzvrseneAkcije.Select(akcija =>
                        new XElement("Akcija",
                            new XElement("VremeAkcije", akcija.VremeAkcije),
                            new XElement("OpisAkcije", akcija.OpisAkcije)
                        )
                    )
                )
            );

            xmlDoc.Root.Add(kvarElement);
            xmlDoc.Save("kvarovi.xml");
        }

        public static List<Kvar> UcitajSveKvaroveIzBaze()
        {
            try
            {
                XDocument xmlDoc = XDocument.Load("kvarovi.xml");

                var kvarovi = xmlDoc.Descendants("Kvar")
                    .Select(kvarElement =>
                    {
                        Kvar kvar = new Kvar
                        {
                            IdKvara = kvarElement.Element("IdKvara").Value,
                            VremeKreiranja = DateTime.Parse(kvarElement.Element("VremeKreiranja").Value),
                            Status = kvarElement.Element("Status").Value,
                            KratakOpis = kvarElement.Element("KratakOpis").Value,
                            ElektricniElement = kvarElement.Element("ElektricniElement").Value,
                            OpisKvara = kvarElement.Element("OpisKvara").Value,
                            IzvrseneAkcije = kvarElement
                                .Element("IzvrseneAkcije")
                                .Elements("Akcija")
                                .Select(akcijaElement =>
                                    new Akcija(
                                        DateTime.Parse(akcijaElement.Element("VremeAkcije").Value),
                                        akcijaElement.Element("OpisAkcije").Value
                                    )
                                )
                                .ToList()
                        };

                        return kvar;
                    })
                    .ToList();

                return kvarovi;
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Baza podataka (kvarovi.xml) nije pronađena.");
                return new List<Kvar>();
            }
        }

        public static void PrikaziKvaroveUVremenskomOpsegu(List<Kvar> kvarovi, DateTime pocetniDatum, DateTime krajnjiDatum)
        {
            List<Kvar> kvaroviUVremenskomOpsegu = kvarovi
                .Where(k => k.VremeKreiranja >= pocetniDatum && k.VremeKreiranja <= krajnjiDatum)
                .ToList();

            Console.WriteLine($"Kvarovi u vremenskom opsegu od {pocetniDatum.ToShortDateString()} do {krajnjiDatum.ToShortDateString()}:");

            if (kvaroviUVremenskomOpsegu.Any())
            {
                foreach (var kvar in kvaroviUVremenskomOpsegu)
                {
                    Console.WriteLine($"Datum kvara: {kvar.VremeKreiranja}, Kratak opis: {kvar.KratakOpis}, Status: {kvar.Status}");
                }
            }
            else
            {
                Console.WriteLine("Nema kvarova u zadatom vremenskom opsegu.");
            }
        }
        public double Prioritet
        {
            get
            {
                double prioritet = 0;

                //dodaj prioritet za svaki dan koji je prošao od prvog registrovanja kvara
                prioritet += (DateTime.Now - VremeKreiranja).Days;

                //smanji prioritet za svaku izvršenu akciju
                prioritet -= IzvrseneAkcije.Count * 0.5;

                return prioritet;
            }
        }



        public static void IzaberiKvar(List<Kvar> kvarovi)
        {
            Console.WriteLine("Izaberite ID kvara za prikaz detalja:");
            string idKvara = Console.ReadLine();

            Kvar izabraniKvar = kvarovi.FirstOrDefault(kvar => kvar.IdKvara == idKvara);

            if (izabraniKvar != null)
            {
                Console.WriteLine($"Detalji izabranog kvara (ID: {izabraniKvar.IdKvara}):");
                Console.WriteLine($"Vreme kreiranja: {izabraniKvar.VremeKreiranja}");
                Console.WriteLine($"Status: {izabraniKvar.Status}");
                Console.WriteLine($"Kratak opis: {izabraniKvar.KratakOpis}");
                Console.WriteLine($"Električni element: {izabraniKvar.ElektricniElement}");
                Console.WriteLine($"Opis kvara: {izabraniKvar.OpisKvara}");

                Console.WriteLine("Izvršene akcije:");
                foreach (var akcija in izabraniKvar.IzvrseneAkcije)
                {
                    Console.WriteLine($"- Vreme: {akcija.VremeAkcije}, Opis: {akcija.OpisAkcije}");
                }

                if (izabraniKvar.Status == "U popravci")
                {
                    Console.WriteLine($"Prioritet kvara: {izabraniKvar.Prioritet}");

                    Console.WriteLine("Kvar je u statusu 'U popravci'. Želite li ažurirati podatke o kvaru? (da/ne)");
                    string odgovor = Console.ReadLine().ToLower();

                    if (odgovor == "da")
                    {
                        Console.WriteLine("Unesite nove podatke o kvaru:");

                        Console.Write("Novi kratak opis kvara: ");
                        string noviKratakOpis = Console.ReadLine();
                        izabraniKvar.KratakOpis = noviKratakOpis;

                        Console.Write("Novi električni element kvara: ");
                        string noviElektricniElement = Console.ReadLine();
                        izabraniKvar.ElektricniElement = noviElektricniElement;

                        Console.Write("Novi tekstualni opis kvara: ");
                        string noviOpisKvara = Console.ReadLine();
                        izabraniKvar.OpisKvara = noviOpisKvara;

                        Console.WriteLine("Podaci o kvaru su ažurirani.");

                        //promena statusa 
                        Console.WriteLine("Želite li promeniti status kvara? (da/ne)");
                        string promeniStatusOdgovor = Console.ReadLine().ToLower();

                        if (promeniStatusOdgovor == "da")
                        {
                            Console.WriteLine("Izaberite novi status (Testiranje/Zatvoreno):");
                            string noviStatus = Console.ReadLine();

                            if (noviStatus == "Testiranje" || noviStatus == "Zatvoreno")
                            {
                                izabraniKvar.PostaviStatus(noviStatus);
                                Console.WriteLine($"Status kvara promenjen u: {noviStatus}");

                                izabraniKvar.SacuvajUBazu();
                            }
                            else
                            {
                                Console.WriteLine("Nevalidan unos za novi status.");
                            }
                        }

                    }
                }
            }
            else
            {
                Console.WriteLine("Kvar sa unetim ID-om nije pronađen.");
            }
        }


        public static Kvar UnesiPodatke()
        {

            string idKvara;
            string elektricniElement;
            string naponskiNivo;

            Console.WriteLine("Unesite podatke o kvaru:");

            Console.WriteLine("ID Kvara: ");
            idKvara = Console.ReadLine();

            Console.Write("Naziv Elementa: ");
            elektricniElement = Console.ReadLine();

            Console.Write("Naponski Nivo: ");
            naponskiNivo = Console.ReadLine();

            Console.Write("Broj izvršenih akcija: ");
            int brojAkcija;
            while (!int.TryParse(Console.ReadLine(), out brojAkcija) || brojAkcija < 0)
            {
                Console.WriteLine("Molimo vas da unesete pozitivan ceo broj za broj akcija.");
            }


            Kvar noviKvar = new Kvar
            {
                IdKvara = idKvara,
                ElektricniElement = elektricniElement,
                NaponskiNivo = naponskiNivo
            };


            for (int i = 0; i < brojAkcija; i++)
            {
                Console.WriteLine($"Unesite detalje za akciju {i + 1}:");

                DateTime vremeAkcije;

                Console.Write("Vreme izvršenja (u formatu dd/MM/yyy HH:mm:ss): ");
                while (!DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy HH:mm:ss", null, System.Globalization.DateTimeStyles.None, out vremeAkcije))
                {
                    Console.WriteLine("Nevalidan format vremena. Molimo vas da unesete vreme u ispravnom formatu.");
                }

                Console.Write("Opis akcije: ");
                string opisAkcije = Console.ReadLine();

                noviKvar.DodajAkciju(vremeAkcije, opisAkcije);

            }

            return noviKvar;
        }

        public enum TipDokumenta
        {
            Excel,
            PDF,
            CSV
        }
        public void KreirajDokument(string putanja, TipDokumenta tipDokumenta)
        {
            switch (tipDokumenta)
            {
                case TipDokumenta.Excel:
                    KreirajExcelDokument(putanja);
                    break;
                case TipDokumenta.PDF:
                    // KreirajPdfDokument(putanja);
                    break;
                case TipDokumenta.CSV:
                    KreirajCsvDokument(putanja);
                    break;
                default:
                    Console.WriteLine("Nepoznat tip dokumenta.");
                    break;
            }
        }

        private void KreirajExcelDokument(string putanja)
        {
            /* using (ExcelPackage excelPackage = new ExcelPackage())
             {
                 ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets.Add("Podaci o Kvaru");

                 PopuniTabelu(worksheet);

                 FileInfo excelFile = new FileInfo(putanja);
                 excelPackage.SaveAs(excelFile);
             } */

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Podaci o Kvaru");

                PopuniTabelu(worksheet);

                workbook.SaveAs(putanja);
            }
        }

        private void PopuniTabelu(IXLWorksheet worksheet)
        {
            worksheet.Cell("A1").Value = "ID Kvara";
            worksheet.Cell("B1").Value = "Naziv Elementa";
            worksheet.Cell("C1").Value = "Naponski Nivo";
            worksheet.Cell("D1").Value = "Spisak Izvršenih Akcija";

            worksheet.Cell("A2").Value = IdKvara;
            worksheet.Cell("B2").Value = ElektricniElement;
            worksheet.Cell("C2").Value = NaponskiNivo;

            int row = 3;
            foreach (var akcija in IzvrseneAkcije)
            {
                worksheet.Cell($"D{row}").Value = $"{akcija.VremeAkcije} - {akcija.OpisAkcije}";
                row++;
            }
        }



        private void KreirajCsvDokument(string putanja)
        {
            StringBuilder csvContent = new StringBuilder();

            // Dodaj header
            csvContent.AppendLine("ID Kvara, Naziv Elementa, Naponski Nivo, Spisak Izvršenih Akcija");

            // Dodaj podatke
            csvContent.AppendLine($"{IdKvara}, {ElektricniElement}, {NaponskiNivo}, {IzvrseneAkcijeString()}");

            // Sačuvaj u CSV datoteku
            File.WriteAllText(putanja, csvContent.ToString());
        }

        private string IzvrseneAkcijeString()
        {
            StringBuilder sb = new StringBuilder();
            foreach (var akcija in IzvrseneAkcije)
            {
                sb.Append($"{akcija.VremeAkcije} - {akcija.OpisAkcije}; ");
            }
            return sb.ToString().TrimEnd(' ', ';'); // Ukloni poslednji razmak i ;
        }

        public Kvar(string idKvara, string elektricniElement, string naponskiNivo)
        {
            IdKvara = idKvara;
            ElektricniElement = elektricniElement;
            NaponskiNivo = naponskiNivo;

            VremeKreiranja = DateTime.Now;
            Status = "Nepotvrđen";

            IzvrseneAkcije = new List<Akcija>();
        }























    }
}