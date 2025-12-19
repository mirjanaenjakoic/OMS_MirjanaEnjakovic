using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using OMS_ERS;
 

namespace ElementiTest
{
    [TestClass]
    public class ElementiTest
    {
        [TestMethod]
        public void DodajeElementUListu()
        {
            // postavka
            ElektricniElementi elektricniElementi = new ElektricniElementi();
            ElektricniElementi noviElement = new ElektricniElementi { ID = 1, Naziv = "TestElement", Tip = "TestTip", Napon = Napon.SrednjiNapon, Lokacija = new System.Tuple<double, double>(0, 0) };

            // funckija
            elektricniElementi.DodajElement(noviElement);

            // Assert
            //Assert.Contains(noviElement, elektricniElementi.Elementi);
            CollectionAssert.Contains(elektricniElementi.Elementi, noviElement);
        }

       
    }
}
                  /*

        public void DodajeElementUListu()
        {
            // postavka
            ElektricniElementi elektricniElementi = new ElektricniElementi();
            ElektricniElementi noviElement = new ElektricniElementi { ID = 1, Naziv = "TestElement", Tip = "TestTip", Napon = Napon.SrednjiNapon, Lokacija = new System.Tuple<double, double>(0, 0) };

            // funckija
            elektricniElementi.DodajElement(noviElement);

            // Assert
            Assert.Contains(noviElement, elektricniElementi.Elementi);
        }


        [Test]
        public void PrikaziInformacijeOElementima_PrikazujeInformacije()
        {
            // postavka
            ElektricniElementi elektricniElementi = new ElektricniElementi();
            ElektricniElementi noviElement = new ElektricniElementi { ID = 1, Naziv = "TestElement", Tip = "TestTip", Napon = Napon.SrednjiNapon, Lokacija = new System.Tuple<double, double>(0, 0) };
            elektricniElementi.DodajElement(noviElement);

            // funkcija

            //umjesto konozle upise u stringwriter
            System.Console.SetOut(new System.IO.StringWriter());
            elektricniElementi.PrikaziInformacijeOElementima();
            string output = System.Console.Out.ToString().Trim();

            // Assert
            Assert.IsTrue(output.Contains("TestElement"));
            Assert.IsTrue(output.Contains("TestTip"));
            Assert.IsTrue(output.Contains("SrednjiNapon"));
            Assert.IsTrue(output.Contains("(0, 0)"));
        }
    }
}                                                                                                          */
