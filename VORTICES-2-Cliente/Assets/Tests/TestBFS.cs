using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using Vortices;

/// <summary>
/// UT05 — BFS del laberinto.
/// Verifica que MazeAlgorithm.FindPath, usando el layout generado por ComputeLayout,
/// produce una ruta válida: llega a la meta, solo atraviesa pasos sin pared,
/// y la longitud coincide entre dos ejecuciones con la misma sesión.
/// </summary>
public class TestBFS
{
    [Test]
    public void Ruta_LlegaAMeta()
    {
        var layout = new MazeAlgorithm().ComputeLayout("sesion_test", 5, 5);
        var start  = Vector2Int.zero;
        var goal   = new Vector2Int(4, 4);

        var path = MazeAlgorithm.FindPath(layout, start, goal);

        Assert.IsNotNull(path, "FindPath devolvió null — sin ruta en un laberinto perfecto.");
        Assert.AreEqual(start, path[0],          "La ruta no empieza en la celda inicial.");
        Assert.AreEqual(goal,  path[path.Count - 1], "La ruta no termina en la meta.");
    }

    [Test]
    public void Ruta_SoloPasosValidos()
    {
        var layout = new MazeAlgorithm().ComputeLayout("sesion_test", 5, 5);
        var start  = Vector2Int.zero;
        var goal   = new Vector2Int(4, 4);

        var path = MazeAlgorithm.FindPath(layout, start, goal);
        Assert.IsNotNull(path);

        for (int i = 0; i < path.Count - 1; i++)
        {
            var from = path[i];
            var to   = path[i + 1];

            // Pasos adyacentes (distancia Manhattan = 1)
            int dist = Mathf.Abs(to.x - from.x) + Mathf.Abs(to.y - from.y);
            Assert.AreEqual(1, dist, $"Paso {i}→{i+1}: celdas no adyacentes ({from}→{to}).");

            // Sin pared entre ellas
            var neighbors = MazeAlgorithm.GetPassableNeighbors(layout, from);
            Assert.IsTrue(neighbors.Contains(to),
                $"Paso {i}→{i+1}: hay una pared entre {from} y {to}.");
        }
    }

    [Test]
    public void Ruta_MismaSesion_MismoLargo()
    {
        var layout1 = new MazeAlgorithm().ComputeLayout("sesion_test", 5, 5);
        var layout2 = new MazeAlgorithm().ComputeLayout("sesion_test", 5, 5);
        var start   = Vector2Int.zero;
        var goal    = new Vector2Int(4, 4);

        var path1 = MazeAlgorithm.FindPath(layout1, start, goal);
        var path2 = MazeAlgorithm.FindPath(layout2, start, goal);

        Assert.AreEqual(path1.Count, path2.Count,
            "La misma sesión produce laberintos distintos — ruta de distinto largo.");
    }
}
