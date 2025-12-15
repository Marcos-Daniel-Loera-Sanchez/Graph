using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Graph
{
    class graph
    {
        private Dictionary<int, List<int>> adjList;

        public graph()
        {
            adjList = new Dictionary<int, List<int>>();
        }

        // Add edge (undirected)
        public void AddEdge(int u, int v)
        {
            if (!adjList.ContainsKey(u))
                adjList[u] = new List<int>();

            if (!adjList.ContainsKey(v))
                adjList[v] = new List<int>();

            adjList[u].Add(v);
            adjList[v].Add(u);
        }

        // BFS traversal
        public void BFS(int start)
        {
            HashSet<int> visited = new HashSet<int>();
            Queue<int> queue = new Queue<int>();

            visited.Add(start);
            queue.Enqueue(start);

            Console.WriteLine("BFS traversal:");

            while (queue.Count > 0)
            {
                int node = queue.Dequeue();
                Console.Write(node + " ");

                foreach (int neighbor in adjList[node])
                {
                    if (!visited.Contains(neighbor))
                    {
                        visited.Add(neighbor);
                        queue.Enqueue(neighbor);
                    }
                }
            }
            Console.WriteLine();
        }
    }
}
