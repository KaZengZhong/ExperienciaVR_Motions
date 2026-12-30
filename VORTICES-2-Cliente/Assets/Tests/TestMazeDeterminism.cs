using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using Vortices;

/// <summary>
/// UT04 — Determinismo del laberinto.
/// Llama directamente a MazeAlgorithm.ComputeLayout (Vortices.Maze.Core),
/// que es el mismo código que usa ProceduralMapGenerator.GenerateMap en producción.
///
/// Cobertura:
///   UT04-A: misma sesión → mismas paredes y mismo orden de tótems.
///   UT04-B: sesiones distintas → al menos una pared difiere.
///
/// No se verifica la asignación de contenido por tótem porque depende de
/// ContentLoader.Instance.Items, que requiere HTTP y no está disponible en EditMode.
/// La asignación sí es determinista dado el mismo orden de tótems: items[placed % items.Count].
/// </summary>
public class TestMazeDeterminism
{
    // ── UT04-A ────────────────────────────────────────────────────────────────

    [Test]
    public void MismaSession_MismoLayout()
    {
        var algo = new MazeAlgorithm();

        MazeAlgorithm.MazeLayout layout1 = algo.ComputeLayout("sesion_test", 5, 5);
        MazeAlgorithm.MazeLayout layout2 = algo.ComputeLayout("sesion_test", 5, 5);

        Assert.That(layout1.wallsHorizontal, Is.EqualTo(layout2.wallsHorizontal),
            "Paredes horizontales difieren con el mismo nombre de sesión.");

        Assert.That(layout1.wallsVertical, Is.EqualTo(layout2.wallsVertical),
            "Paredes verticales difieren con el mismo nombre de sesión.");

        CollectionAssert.AreEqual(layout1.decisionPoints, layout2.decisionPoints,
            "El orden de asignación de tótems difiere con el mismo nombre de sesión.");
    }

    // ── UT04-B ────────────────────────────────────────────────────────────────

    [Test]
    public void SesionDistinta_LayoutDistinto()
    {
        var algo = new MazeAlgorithm();

        MazeAlgorithm.MazeLayout layoutA = algo.ComputeLayout("sesion_A", 5, 5);
        MazeAlgorithm.MazeLayout layoutB = algo.ComputeLayout("sesion_B", 5, 5);

        bool wallsDiffer = false;
        for (int x = 0; x < 5 && !wallsDiffer; x++)
            for (int y = 0; y <= 5 && !wallsDiffer; y++)
                if (layoutA.wallsHorizontal[x, y] != layoutB.wallsHorizontal[x, y])
                    wallsDiffer = true;
        for (int x = 0; x <= 5 && !wallsDiffer; x++)
            for (int y = 0; y < 5 && !wallsDiffer; y++)
                if (layoutA.wallsVertical[x, y] != layoutB.wallsVertical[x, y])
                    wallsDiffer = true;

        Assert.IsTrue(wallsDiffer,
            "Sesiones distintas produjeron el mismo layout — la semilla no varía con el nombre.");
    }
}
