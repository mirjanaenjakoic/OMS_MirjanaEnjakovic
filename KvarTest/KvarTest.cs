using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using OMS_ERS;
using OfficeOpenXml;

namespace KvarTest
{
    [TestClass]
    public class KvarTest
    {
        [TestMethod]
        public void Kvar_Creation_WithoutXml_Success()
        {
            // Postavka
            string idKvara = "123";
            string elektricniElement = "TestElement";
            string naponskiNivo = "TestNapon";

            // Funkcija
            Kvar kvar = new Kvar(idKvara, elektricniElement, naponskiNivo);

            // Assert
            Assert.IsNotNull(kvar);
            Assert.AreEqual(idKvara, kvar.IdKvara);
            Assert.AreEqual(elektricniElement, kvar.ElektricniElement);
            Assert.AreEqual(naponskiNivo, kvar.NaponskiNivo);
            Assert.IsNotNull(kvar.IzvrseneAkcije);
            //CollectionAssert.IsEmpty(kvar.IzvrseneAkcije);
        }
    }
}
