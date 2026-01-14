using System;

namespace TreeTraversal
{

    internal class Node
    {
        public int Data { get; set; } = 0;
        public Node Left { get; set; } = null;
        public Node Right { get; set; } = null;

        public Node(int _data)
        {
            Data = _data;
            Left = null;
            Right = null;
        }
    }

    internal class Program
    {
        private static void PrintPostorder(Node _node)
        {
            if (_node == null)
            {
                return;
            }
            PrintPostorder(_node.Left);
            PrintPostorder(_node.Right);
            Console.WriteLine(_node.Data + " ");
        }

        private static void PrintPreorder(Node _node)
        {
            if (_node == null) return;

            Console.WriteLine(_node.Data);
            PrintPreorder(_node.Left);
            PrintPreorder(_node.Right);
        }

        private static void PrintInorder(Node _node)
        {
            if (_node == null) return;

            PrintInorder(_node.Left);
            Console.WriteLine(_node.Data);
            PrintInorder(_node.Right);
        }

        static void Main(string[] args)
        {
            Node root = new Node(6)
            {
                Left = new Node(7),
                Right = new Node(8)
            };
            root.Left.Left = new Node(9);
            root.Left.Right = new Node(10);

            //Output
            Console.WriteLine("Postorder traversal of binary tree is:");
            PrintPostorder(root);

            Console.WriteLine("Preorder traversal of binary tree is:");
            PrintPreorder(root);

            Console.WriteLine("Inorder traversal of bianry tree is :");
            PrintInorder(root);
        }
    }
}
