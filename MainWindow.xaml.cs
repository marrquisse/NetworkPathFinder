using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects; 
using System.Windows.Shapes;

namespace NetworkPathFinder
{
      public class Node
    {
        public int Id { get; set; }
        public Point Position { get; set; }
        public Ellipse Visual { get; set; }
    }

    public class Edge
    {
        public Node From { get; set; }
        public Node To { get; set; }
        public Line Visual { get; set; }
    }

    public partial class MainWindow : Window
    {
        private List<Node> nodes = new List<Node>();
        private List<Edge> edges = new List<Edge>();

        private Node selectedNodeForEdge = null;
        private Node startNode = null;
        private Node endNode = null;

        private int nodeIdCounter = 0;

      
        private readonly Brush ColorNodeDefault = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#34495E")); 
        private readonly Brush ColorNodeStart = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2ECC71"));   
        private readonly Brush ColorNodeEnd = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E74C3C"));     
        private readonly Brush ColorNodeSelected = Brushes.Orange;
        private readonly Brush ColorEdgeDefault = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#BDC3C7")); 
        private readonly Brush ColorPathPrimary = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E74C3C")); 
        private readonly Brush ColorPathBackup = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3498DB"));  

        public MainWindow()
        {
            InitializeComponent();
        }

         private void GraphCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Point clickPoint = e.GetPosition(GraphCanvas);
            Node clickedNode = GetNodeAtPosition(clickPoint);

            if (clickedNode != null)
            {
          
                if (selectedNodeForEdge == null)
                {
                    selectedNodeForEdge = clickedNode;
                    clickedNode.Visual.Fill = ColorNodeSelected;
                    txtStatus.Text = $"Вибрано вузол {clickedNode.Id}. Виберіть другий для з'єднання.";
                }
                else
                {
                    if (selectedNodeForEdge != clickedNode && !EdgeExists(selectedNodeForEdge, clickedNode))
                    {
                        CreateEdge(selectedNodeForEdge, clickedNode);
                        txtStatus.Text = $"Зв'язок створено: {selectedNodeForEdge.Id} - {clickedNode.Id}";
                    }

                    RestoreNodeColor(selectedNodeForEdge);
                    selectedNodeForEdge = null;
                }
            }
            else
            {
                CreateNode(clickPoint);
            }
        }

        private void GraphCanvas_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            Point clickPoint = e.GetPosition(GraphCanvas);
            Node clickedNode = GetNodeAtPosition(clickPoint);

            if (clickedNode != null)
            {
                if (startNode == null)
                {
                    startNode = clickedNode;
                    clickedNode.Visual.Fill = ColorNodeStart;
                    txtStatus.Text = $"Вузол {clickedNode.Id} призначено СТАРТОМ.";
                }
                else if (endNode == null && clickedNode != startNode)
                {
                    endNode = clickedNode;
                    clickedNode.Visual.Fill = ColorNodeEnd;
                    txtStatus.Text = $"Вузол {clickedNode.Id} призначено ФІНІШЕМ.";
                }
                else
                {
                    txtStatus.Text = "Скидання точок. Призначте заново.";
                    if (startNode != null) startNode.Visual.Fill = ColorNodeDefault;
                    if (endNode != null) endNode.Visual.Fill = ColorNodeDefault;
                    startNode = null;
                    endNode = null;
                }
            }
        }

        private void RestoreNodeColor(Node node)
        {
            if (node == startNode) node.Visual.Fill = ColorNodeStart;
            else if (node == endNode) node.Visual.Fill = ColorNodeEnd;
            else node.Visual.Fill = ColorNodeDefault;
        }

              private void CreateNode(Point position)
        {
        
            Ellipse ellipse = new Ellipse
            {
                Width = 40,
                Height = 40,
                Fill = ColorNodeDefault,
                Stroke = Brushes.White,
                StrokeThickness = 2,
                Tag = nodeIdCounter
            };

           
            ellipse.Effect = new DropShadowEffect
            {
                Color = Colors.Black,
                Direction = 320,
                ShadowDepth = 4,
                Opacity = 0.3,
                BlurRadius = 5
            };

           
            Panel.SetZIndex(ellipse, 10);

            Canvas.SetLeft(ellipse, position.X - 20);
            Canvas.SetTop(ellipse, position.Y - 20);

       
            TextBlock txt = new TextBlock
            {
                Text = nodeIdCounter.ToString(),
                Foreground = Brushes.White,
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                IsHitTestVisible = false
            };

            Panel.SetZIndex(txt, 11); 

            
            double textOffset = nodeIdCounter > 9 ? 8 : 5;
            Canvas.SetLeft(txt, position.X - textOffset);
            Canvas.SetTop(txt, position.Y - 9);

            GraphCanvas.Children.Add(ellipse);
            GraphCanvas.Children.Add(txt);

            nodes.Add(new Node { Id = nodeIdCounter++, Position = position, Visual = ellipse });
        }

      
        private void CreateEdge(Node n1, Node n2)
        {
            Line line = new Line
            {
                X1 = n1.Position.X,
                Y1 = n1.Position.Y,
                X2 = n2.Position.X,
                Y2 = n2.Position.Y,
                Stroke = ColorEdgeDefault,
                StrokeThickness = 3,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round
            };

            Panel.SetZIndex(line, 0);
            GraphCanvas.Children.Add(line);

            edges.Add(new Edge { From = n1, To = n2, Visual = line });
        }

        private Node GetNodeAtPosition(Point p)
        {
            return nodes.FirstOrDefault(n => Math.Pow(n.Position.X - p.X, 2) + Math.Pow(n.Position.Y - p.Y, 2) <= 900); 
        }

        private bool EdgeExists(Node n1, Node n2)
        {
            return edges.Any(e => (e.From == n1 && e.To == n2) || (e.From == n2 && e.To == n1));
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            nodes.Clear();
            edges.Clear();
            GraphCanvas.Children.Clear();
            startNode = null;
            endNode = null;
            selectedNodeForEdge = null;
            nodeIdCounter = 0;
            txtStatus.Text = "Полотно очищено.";
        }

    

        private void BtnFindPaths_Click(object sender, RoutedEventArgs e)
        {
            if (startNode == null || endNode == null)
            {
                MessageBox.Show("Виберіть Старт (ПКМ) та Фініш (ПКМ).");
                return;
            }

          
            foreach (var edge in edges)
            {
                edge.Visual.Stroke = ColorEdgeDefault;
                edge.Visual.StrokeThickness = 3;
                edge.Visual.StrokeDashArray = null; 
            }

           
            var primaryPath = FindShortestPath(startNode, endNode, new HashSet<int>());

            if (primaryPath == null)
            {
                txtStatus.Text = "Шлях не знайдено!";
                return;
            }

           
            HighlightPath(primaryPath, ColorPathPrimary, 5, false);

            HashSet<int> reservedNodes = new HashSet<int>();
            foreach (var node in primaryPath)
            {
                if (node != startNode && node != endNode)
                    reservedNodes.Add(node.Id);
            }

          
            var backupPath = FindShortestPath(startNode, endNode, reservedNodes);

            if (backupPath != null)
            {
               
                HighlightPath(backupPath, ColorPathBackup, 4, true);
                txtStatus.Text = $"✅ Успіх! Основний: {primaryPath.Count} вузлів. Резервний: {backupPath.Count} вузлів.";
            }
            else
            {
                txtStatus.Text = "⚠️ Знайдено лише основний шлях. Резервний неможливий.";
            }
        }

        private List<Node> FindShortestPath(Node start, Node target, HashSet<int> excludedNodeIds)
        {
            var queue = new Queue<Node>();
            var previous = new Dictionary<Node, Node>();
            var visited = new HashSet<int>();

            queue.Enqueue(start);
            visited.Add(start.Id);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                if (current == target) break;

                var neighbors = GetNeighbors(current);
                foreach (var neighbor in neighbors)
                {
                    if (!visited.Contains(neighbor.Id) && !excludedNodeIds.Contains(neighbor.Id))
                    {
                        visited.Add(neighbor.Id);
                        previous[neighbor] = current;
                        queue.Enqueue(neighbor);
                    }
                }
            }

            if (!previous.ContainsKey(target)) return null;

            var path = new List<Node>();
            var curr = target;
            while (curr != null)
            {
                path.Add(curr);
                previous.TryGetValue(curr, out curr);
            }
            path.Reverse();
            return path;
        }

        private List<Node> GetNeighbors(Node node)
        {
            var neighbors = new List<Node>();
            foreach (var edge in edges)
            {
                if (edge.From == node) neighbors.Add(edge.To);
                if (edge.To == node) neighbors.Add(edge.From);
            }
            return neighbors;
        }

      
        private void HighlightPath(List<Node> path, Brush color, double thickness, bool isDashed)
        {
            for (int i = 0; i < path.Count - 1; i++)
            {
                Node n1 = path[i];
                Node n2 = path[i + 1];

                var edge = edges.FirstOrDefault(e => (e.From == n1 && e.To == n2) || (e.From == n2 && e.To == n1));
                if (edge != null)
                {
                    edge.Visual.Stroke = color;
                    edge.Visual.StrokeThickness = thickness;

                    if (isDashed)
                    {
                      
                        edge.Visual.StrokeDashArray = new DoubleCollection { 2, 2 };
                    }
                    else
                    {
                        edge.Visual.StrokeDashArray = null;
                    }
                }
            }
        }
    }
}