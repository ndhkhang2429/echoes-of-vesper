using EchoGame.UI.Results;
using NUnit.Framework;

namespace EchoGame.Tests
{
    public class ResultsTests
    {
        [Test]
        public void CompareToPar_UnderOnOver()
        {
            Assert.AreEqual(ParResult.Under, ResultsMath.CompareToPar(0, 1));
            Assert.AreEqual(ParResult.On, ResultsMath.CompareToPar(1, 1));
            Assert.AreEqual(ParResult.On, ResultsMath.CompareToPar(0, 0));
            Assert.AreEqual(ParResult.Over, ResultsMath.CompareToPar(3, 2));
        }

        [Test]
        public void ParLabel_MatchesResult()
        {
            Assert.AreEqual("UNDER PAR!", ResultsMath.ParLabel(ParResult.Under));
            Assert.AreEqual("ON PAR", ResultsMath.ParLabel(ParResult.On));
            Assert.AreEqual("OVER PAR", ResultsMath.ParLabel(ParResult.Over));
        }

        [Test]
        public void FormatEchoes_ShowsEchoesAndPar()
        {
            Assert.AreEqual("2 / PAR 1", ResultsMath.FormatEchoes(2, 1));
            Assert.AreEqual("0 / PAR 0", ResultsMath.FormatEchoes(0, 0));
        }

        [Test]
        public void NextLevelIndex_StopsAtTheLastLevel()
        {
            Assert.AreEqual(1, ResultsMath.NextLevelIndex(0, 5));
            Assert.AreEqual(4, ResultsMath.NextLevelIndex(3, 5));
            Assert.AreEqual(-1, ResultsMath.NextLevelIndex(4, 5));
            Assert.AreEqual(-1, ResultsMath.NextLevelIndex(0, 1));
            Assert.AreEqual(-1, ResultsMath.NextLevelIndex(-1, 5));
        }
    }
}
