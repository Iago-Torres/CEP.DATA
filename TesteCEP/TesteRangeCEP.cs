using CEP.DATA;

namespace TesteCEP
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public async Task TestaCEP()
        {
            for (int i = 0; i <= 0; i++)
            {
                ConsultaCEP oConsulta = await ConsultaCEP.BuscaCEP(i.ToString());
                if (oConsulta == null)
                {
                    TestContext.WriteLine($"o CEP {i.ToString()} não foi encontrado.");
                }
                else
                {
                    TestContext.WriteLine(oConsulta.ToString());
                }
            }
            Assert.Pass();
        }

        [TestCase("InsiraCEP")]
        public async Task TestaCEP(string cep)
        {
            ConsultaCEP oConsulta = await ConsultaCEP.BuscaCEP(cep);
            if (oConsulta == null)
            {
                TestContext.WriteLine($"O CEP {cep} não foi encontrado.");
            }
            else
            {
                TestContext.WriteLine(oConsulta.ToString());
            }
        }
    }
}