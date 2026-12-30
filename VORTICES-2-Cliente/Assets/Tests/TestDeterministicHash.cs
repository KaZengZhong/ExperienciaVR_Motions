using NUnit.Framework;
using Vortices;

public class TestDeterministicHash
{
    [Test]
    public void MismoNombre_MismaSemilla()
    {
        int seed1 = MazeAlgorithm.DeterministicHash("sesion1");
        int seed2 = MazeAlgorithm.DeterministicHash("sesion1");
        Assert.AreEqual(seed1, seed2);
    }

    [Test]
    public void NombresDistintos_SemillasDistintas()
    {
        int seed1 = MazeAlgorithm.DeterministicHash("sesion1");
        int seed2 = MazeAlgorithm.DeterministicHash("sesion2");
        Assert.AreNotEqual(seed1, seed2);
    }
}
