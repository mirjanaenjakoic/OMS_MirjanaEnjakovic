using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static OMS_ERS.Kvar;

namespace OMS_ERS
{
    public interface KvarI
    {/*
        void UnesiOpisKvara(string opis);
        void UnesiElementKvara(string element);
        void UnesiTekstualniOpis(string tekst);
      */ 
        void DodajAkciju(DateTime vremeAkcije, string opisAkcije);
       
        string IdKvara { get; }
        DateTime VremeKreiranja { get; }
        string Status { get; }

        string KratakOpis { get; set; }
        string ElektricniElement { get; set; }
        string OpisKvara { get; set; }
        List<Akcija> IzvrseneAkcije { get; }


        void PostaviStatus(string noviStatus);
        void SacuvajUBazu();

    }
}
