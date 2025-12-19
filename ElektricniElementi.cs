using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public enum Napon
{
    SrednjiNapon,
    VisokiNapon,
    NizakNapon
}

namespace OMS_ERS
{


    public class ElektricniElementi
    {
       
        public int ID { get; set; }
        public string Naziv { get; set; }
        public string Tip { get; set; }
        public Napon Napon { get; set; }
        public Tuple<double, double> Lokacija { get; set; }

        private List<ElektricniElementi> elementi;


        private HashSet<string> tipovi;  //dodajemo ovo da cuvamo tipove u txt



        public ElektricniElementi()
        {
            TipoviFajl ti = new TipoviFajl();

            elementi = new List<ElektricniElementi>();
            tipovi = new HashSet<string>();
            ti.UcitajTipoveIzFajla("tipovi.txt");
        }

        public void DodajElement(ElektricniElementi element)
        {
            TipoviFajl ti = new TipoviFajl();
            elementi.Add(element);
            // SacuvajTipoveUFajl("tipovi.txt");
            if (!tipovi.Contains(element.Tip))
            {
                ti.SacuvajTipoveUFajl("tipovi.txt", element.Tip);

            }
        }

        //da se ne ponavljaju

        public void UnesiElement()
        {
            Console.WriteLine("Unesite podatke o električnom elementu:");

            Console.Write("ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Naziv: ");
            string naziv = Console.ReadLine();

            Console.Write("Tip: ");
            string tip = Console.ReadLine();


            Console.Write("Unesite naponski nivo (SrednjiNapon/VisokiNapon/NizakNapon): ");
            string unosNapona = Console.ReadLine();

            Napon napon;


            if (!Enum.TryParse(unosNapona, out napon) && !Enum.IsDefined(typeof(Napon), napon))
            {

                napon = Napon.SrednjiNapon;
            }
            Console.WriteLine($"Uneti naponski nivo: {napon}");

            Console.Write("Lokacija - X koordinata: ");
            double xKoordinata = double.Parse(Console.ReadLine());

            Console.Write("Lokacija - Y koordinata: ");
            double yKoordinata = double.Parse(Console.ReadLine());

            ElektricniElementi noviElement = new ElektricniElementi
            {
                ID = id,
                Naziv = naziv,
                Tip = tip,
                Napon = napon,
                Lokacija = new Tuple<double, double>(xKoordinata, yKoordinata)
            };

            DodajElement(noviElement);
        }
                /*
        private void UcitajTipoveIzFajla(string putanja)
        {
            try
            {
                string[] linije = File.ReadAllLines(putanja);
                foreach (string linija in linije)
                {
                    Console.WriteLine($"Učitan tip: {linija}");
                    tipovi.Add(linija);
                }
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Fajl sa tipovima nije pronađen. ");
            }
        }
                */
       /*
        private void SacuvajTipoveUFajl(string putanja, string tip)
        {
            try
            {

                //   File.WriteAllLines(putanja, elementi.Select(e => e.Tip));
                File.AppendAllText(putanja, tip + Environment.NewLine);
                Console.WriteLine("Tipovi su sačuvani u fajl.");
                PrikaziTipove();
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Greška pri čuvanju tipova u fajl: {ex.Message}");
            }
            //  UcitajTipoveIzFajla(putanja);
        }      */
            /*
        public void PrikaziTipove()
        {
            Console.WriteLine("Trenutni tipovi u fajlu 'tipovi.txt':");
            foreach (var tip in tipovi)
            {
                Console.WriteLine(tip);
            }
        }    */

        public void PrikaziInformacijeOElementima()
        {
            Console.WriteLine("Evidencija električnih elemenata:\n");

            foreach (var element in elementi)
            {
                Console.WriteLine($"ID: {element.ID}");
                Console.WriteLine($"Naziv: {element.Naziv}");
                Console.WriteLine($"Tip: {element.Tip}");
                Console.WriteLine($"Naponski Nivo: {element.Napon}");
                Console.WriteLine($"Lokacija: ({element.Lokacija.Item1}, {element.Lokacija.Item2})\n");
            }

            // Nakon prikaza informacija o elementima, sacuvaj tipove u fajl
            // SacuvajTipoveUFajl("tipovi.txt",element.Tip);
        }

        public List<ElektricniElementi> Elementi
        {
            get { return elementi; }
        }



    }
}
