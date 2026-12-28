using NUnit.Framework;

namespace HelpIR.Tests.EditMode
{
    public class HelpIRSetupTests
    {
        [Test]
        public void NamespaceAndEnum_AreAccessible()
        {
            Assert.AreEqual(CorSetor.Azul, (CorSetor)0);
            Assert.AreEqual(CorSetor.Verde, (CorSetor)1);
            Assert.AreEqual(CorSetor.Amarelo, (CorSetor)2);
        }
    }
}
