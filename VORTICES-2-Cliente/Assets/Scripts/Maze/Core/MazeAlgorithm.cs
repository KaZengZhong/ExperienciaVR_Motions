using System.Collections.Generic;
using UnityEngine;

namespace Vortices
{
    /// <summary>
    /// Algoritmo puro del laberinto: sin MonoBehaviour, sin GameObjects.
    /// Vive en Vortices.Maze.Core para que los tests EditMode puedan referenciarlo
    /// sin depender de Assembly-CSharp.
    /// </summary>
    public class MazeAlgorithm
    {
        private bool[,] wallsHorizontal;
        private bool[,] wallsVertical;
        private bool[,] visited;
        private int gridWidth;
        private int gridHeight;

        public struct MazeLayout
        {
            public bool[,] wallsHorizontal;  // [w, h+1]
            public bool[,] wallsVertical;    // [w+1, h]
            /// <summary>Puntos de decisión (3+ vecinos) sin inicio ni meta, ya barajados.</summary>
            public List<Vector2Int> decisionPoints;
            public int width;
            public int height;
        }

        // ── Generación ────────────────────────────────────────────────────────────

        /// <summary>
        /// Genera el layout de forma determinista a partir del nombre de sesión.
        /// No crea GameObjects. Idéntico al flujo de GenerateMap de ProceduralMapGenerator.
        /// </summary>
        public MazeLayout ComputeLayout(string sessionName, int w, int h)
        {
            gridWidth  = w;
            gridHeight = h;

            wallsHorizontal = new bool[w, h + 1];
            wallsVertical   = new bool[w + 1, h];
            visited         = new bool[w, h];

            for (int x = 0; x <= w; x++)
                for (int y = 0; y < h; y++)
                    wallsVertical[x, y] = true;
            for (int x = 0; x < w; x++)
                for (int y = 0; y <= h; y++)
                    wallsHorizontal[x, y] = true;

            Random.InitState(DeterministicHash(sessionName));
            RecursiveBacktrack(0, 0);

            var start = Vector2Int.zero;
            var goal  = new Vector2Int(w - 1, h - 1);
            List<Vector2Int> dp = FindAllDecisionPoints();
            dp.RemoveAll(c => c == start || c == goal);
            Shuffle(dp);

            return new MazeLayout
            {
                wallsHorizontal = wallsHorizontal,
                wallsVertical   = wallsVertical,
                decisionPoints  = dp,
                width           = w,
                height          = h
            };
        }

        public static int DeterministicHash(string s)
        {
            unchecked
            {
                int hash = 17;
                foreach (char c in s)
                    hash = hash * 31 + c;
                return Mathf.Abs(hash);
            }
        }

        private void RecursiveBacktrack(int x, int y)
        {
            visited[x, y] = true;
            var directions = new List<Vector2Int>
            {
                Vector2Int.up, Vector2Int.down,
                Vector2Int.left, Vector2Int.right
            };
            Shuffle(directions);

            foreach (var dir in directions)
            {
                int nx = x + dir.x;
                int ny = y + dir.y;
                if (nx >= 0 && nx < gridWidth && ny >= 0 && ny < gridHeight && !visited[nx, ny])
                {
                    if (dir == Vector2Int.right) wallsVertical[x + 1, y]   = false;
                    if (dir == Vector2Int.left)  wallsVertical[x, y]       = false;
                    if (dir == Vector2Int.up)    wallsHorizontal[x, y + 1] = false;
                    if (dir == Vector2Int.down)  wallsHorizontal[x, y]     = false;
                    RecursiveBacktrack(nx, ny);
                }
            }
        }

        private List<Vector2Int> FindAllDecisionPoints()
        {
            var points = new List<Vector2Int>();
            for (int x = 0; x < gridWidth; x++)
                for (int y = 0; y < gridHeight; y++)
                {
                    var cell = new Vector2Int(x, y);
                    if (CountPassableNeighbors(cell) >= 3)
                        points.Add(cell);
                }
            return points;
        }

        private int CountPassableNeighbors(Vector2Int cell)
        {
            int x = cell.x, y = cell.y, count = 0;
            if (x + 1 < gridWidth  && !wallsVertical[x + 1, y])   count++;
            if (x > 0              && !wallsVertical[x, y])         count++;
            if (y + 1 < gridHeight && !wallsHorizontal[x, y + 1])  count++;
            if (y > 0              && !wallsHorizontal[x, y])       count++;
            return count;
        }

        private static void Shuffle(List<Vector2Int> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        // ── BFS (UT05) ────────────────────────────────────────────────────────────

        /// <summary>Ruta mínima BFS entre dos celdas del layout dado.</summary>
        public static List<Vector2Int> FindPath(MazeLayout layout, Vector2Int start, Vector2Int end)
        {
            var queue    = new Queue<Vector2Int>();
            var cameFrom = new Dictionary<Vector2Int, Vector2Int>();

            queue.Enqueue(start);
            cameFrom[start] = start;

            while (queue.Count > 0)
            {
                Vector2Int current = queue.Dequeue();
                if (current == end) break;

                foreach (var neighbor in GetPassableNeighbors(layout, current))
                    if (!cameFrom.ContainsKey(neighbor))
                    {
                        cameFrom[neighbor] = current;
                        queue.Enqueue(neighbor);
                    }
            }

            if (!cameFrom.ContainsKey(end)) return null;

            var path = new List<Vector2Int>();
            var node = end;
            while (node != start) { path.Add(node); node = cameFrom[node]; }
            path.Add(start);
            path.Reverse();
            return path;
        }

        /// <summary>Vecinos accesibles de una celda según las paredes del layout.</summary>
        public static List<Vector2Int> GetPassableNeighbors(MazeLayout layout, Vector2Int cell)
        {
            var neighbors = new List<Vector2Int>();
            int x = cell.x, y = cell.y;

            if (x + 1 < layout.width  && !layout.wallsVertical[x + 1, y])   neighbors.Add(new Vector2Int(x + 1, y));
            if (x > 0                 && !layout.wallsVertical[x, y])         neighbors.Add(new Vector2Int(x - 1, y));
            if (y + 1 < layout.height && !layout.wallsHorizontal[x, y + 1])  neighbors.Add(new Vector2Int(x, y + 1));
            if (y > 0                 && !layout.wallsHorizontal[x, y])       neighbors.Add(new Vector2Int(x, y - 1));

            return neighbors;
        }

        // ── Asignación de contenido (UT06) ────────────────────────────────────────

        /// <summary>
        /// Índice del ítem que corresponde al tótem en posición <paramref name="totemPosition"/>
        /// de un catálogo de <paramref name="itemCount"/> ítems. Cicla con módulo.
        /// </summary>
        public static int ContentIndex(int totemPosition, int itemCount) => totemPosition % itemCount;

    }
}
