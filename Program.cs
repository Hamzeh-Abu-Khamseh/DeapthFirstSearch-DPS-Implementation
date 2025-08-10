using System;
using static Graph;


public class Graph
{

    public enum enGraphDirectionType
    {
        Undirected = 0,
        Directed = 1
    }
    private int[,] _adjacencyMatrix;
    private Dictionary<string, int> _vertexDictionary;
    private int _numberOfVertices;
    private enGraphDirectionType _graphDirectionType = enGraphDirectionType.Undirected;

    public Graph(List<string> vertices, enGraphDirectionType graphDirectionType = enGraphDirectionType.Undirected)
    {
        _numberOfVertices = vertices.Count;
        _graphDirectionType = graphDirectionType;
        _adjacencyMatrix = new int[_numberOfVertices, _numberOfVertices];
        _vertexDictionary = new Dictionary<string, int>();

        for (int i = 0; i < _numberOfVertices; i++)
        {
            _vertexDictionary[vertices[i]] = i;
        }
    }
    public void AddEdge(string source, string destination, int weight)
    {
        if (_vertexDictionary.ContainsKey(source) && _vertexDictionary.ContainsKey(destination))
        {
            int sourceIndex = _vertexDictionary[source];
            int destinationIndex = _vertexDictionary[destination];
            _adjacencyMatrix[sourceIndex, destinationIndex] = weight;

            // Add the reverse edge for undirected graphs
            if (_graphDirectionType == enGraphDirectionType.Undirected)
            {
                _adjacencyMatrix[destinationIndex, sourceIndex] = weight;
            }
        }
        else
        {
            Console.WriteLine($"Invalid vertices: {source} or {destination}");
        }
    }

    // Display the adjacency matrix
    public void DisplayGraph(string message)
    {
        Console.WriteLine("\n" + message + "\n");
        Console.Write("  ");
        foreach (var vertex in _vertexDictionary.Keys)
        {
            Console.Write(vertex + " ");
        }
        Console.WriteLine();

        foreach (var source in _vertexDictionary)
        {
            Console.Write(source.Key + " ");
            for (int j = 0; j < _numberOfVertices; j++)
            {
                Console.Write(_adjacencyMatrix[source.Value, j] + " ");
            }
            Console.WriteLine();
        }
    }

    public void DFS(string StartVertex)
    {
        if (!_vertexDictionary.ContainsKey(StartVertex))
        {
            Console.WriteLine($"Vertex {StartVertex} does not exist in the graph.");
            return;
        }

        bool[] visited = new bool[_numberOfVertices];

        Stack<int> stack = new Stack<int>();
        int startIndex = _vertexDictionary[StartVertex];
        stack.Push(startIndex);

        Console.WriteLine($"\nDFS starting from vertex {StartVertex}:");
        while (stack.Count > 0)
        {
            int currentVertex = stack.Pop();

            if (visited[currentVertex])
            {
                continue;
            }
            visited[currentVertex] = true;
            Console.Write(GetVertexName(currentVertex) + " ");

            for (int i = 0; i < _numberOfVertices; i++)
            {
                if (_adjacencyMatrix[currentVertex, i] > 0 && !visited[i])
                {
                    stack.Push(i);
                }
            }

        }
    }
    


    // Helper method to get vertex name by index
    private string GetVertexName(int index)
    {
        foreach (var pair in _vertexDictionary)
        {
            if (pair.Value == index)
                return pair.Key;
        }
        return null;
    }

    // Main method to demonstrate the graph and traversal algorithms
    public static void Main(string[] args)
    {
        // Define vertices
        List<string> vertices = new List<string> { "0", "1", "2", "3", "4" };

        // Create an undirected graph
        Graph graph = new Graph(vertices, enGraphDirectionType.Undirected);

        // Add edges
        graph.AddEdge("0", "1", 1);
        graph.AddEdge("0", "2", 1);
        graph.AddEdge("0", "3", 1);


        graph.AddEdge("2", "3", 1);
        graph.AddEdge("2", "4", 1);



        // Display the graph
        graph.DisplayGraph("Adjacency Matrix (Undirected Graph):");

        // Perform BFS 
        
        graph.DFS("0");

        Console.ReadKey();
    }
}