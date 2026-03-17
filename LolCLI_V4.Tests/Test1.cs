namespace LolCLI_V4.Tests
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        [DataRow("Parzival;a mágányos Hős;Fighter; Fighter; 500;45;2,2", 10, 64.8)]
        [DataRow("Parzival;a mágányos Hős;Fighter; Fighter; 500;45;2,2", 1, 45.0)]
        [DataRow("Parzival;a mágányos Hős;Fighter; Fighter; 500;45;2,2", 5, 53.8)]
        [DataRow("Parzival;a mágányos Hős;Fighter; Fighter; 500;45;2,2", 18, 82.4)]
        public void AdLevelTest(string hosAdat, int szint, double vartAd)
        {
            Hos hos = new(hosAdat);
            double actualAd = hos.ADLevel(szint);
            Assert.AreEqual(vartAd, actualAd);
        }
    }
}
