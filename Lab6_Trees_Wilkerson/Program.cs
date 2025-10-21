using System;
using System.Collections.Generic;

namespace Lab6_Trees_Wilkerson
{
    /// <summary>
    /// Represents a node in a binary tree structure
    /// </summary>
    public class TreeNode
    {
        public int Value { get; set; }
        public TreeNode Left { get; set; }
        public TreeNode Right { get; set; }

        /// <summary>
        /// Initializes a new TreeNode with the specified value
        /// </summary>
        /// <param name="value">The integer value stored in the node</param>
        public TreeNode(int value)
        {
            Value = value;
            Left = null;
            Right = null;
        }
    }

    internal class Program
    {
        /// <summary>
        /// Performs inorder traversal (Left, Root, Right) of a binary tree
        /// Complexity: O(n) where n is the number of nodes in the tree
        /// </summary>
        /// <param name="node">The root node of the tree/subtree to traverse</param>
        /// <param name="output">List to store the traversal results in order</param>
        static void Inorder(TreeNode node, List<int> output)
        {
            if (node == null)
                return;

            Inorder(node.Left, output);
            output.Add(node.Value);
            Inorder(node.Right, output);
        }

        /// <summary>
        /// Performs preorder traversal (Root, Left, Right) of a binary tree
        /// Complexity: O(n) where n is the number of nodes in the tree
        /// </summary>
        /// <param name="node">The root node of the tree/subtree to traverse</param>
        /// <param name="output">List to store the traversal results in order</param>
        static void Preorder(TreeNode node, List<int> output)
        {
            if (node == null)
                return;

            output.Add(node.Value);
            Preorder(node.Left, output);
            Preorder(node.Right, output);
        }

        /// <summary>
        /// Performs postorder traversal (Left, Right, Root) of a binary tree
        /// Complexity: O(n) where n is the number of nodes in the tree
        /// </summary>
        /// <param name="node">The root node of the tree/subtree to traverse</param>
        /// <param name="output">List to store the traversal results in order</param>
        static void Postorder(TreeNode node, List<int> output)
        {
            if (node == null)
                return;

            Postorder(node.Left, output);
            Postorder(node.Right, output);
            output.Add(node.Value);
        }

        /// <summary>
        /// Calculates the height of a binary tree (longest path from root to leaf in edges)
        /// Complexity: O(n) where n is the number of nodes in the tree
        /// </summary>
        /// <param name="node">The root node of the tree/subtree to measure</param>
        /// <returns>The height of the tree in edges, -1 if node is null</returns>
        static int Height(TreeNode node)
        {
            if (node == null)
                return -1; // Height in edges: empty tree has height -1

            int leftHeight = Height(node.Left);
            int rightHeight = Height(node.Right);

            return Math.Max(leftHeight, rightHeight) + 1;
        }

        /// <summary>
        /// Calculates the depth of a target value in the tree (path length from root to target in edges)
        /// Complexity: O(h) where h is the height of the tree, O(n) worst case for unbalanced trees
        /// </summary>
        /// <param name="root">The root node of the tree to search</param>
        /// <param name="target">The value to find the depth of</param>
        /// <returns>The depth of the target node in edges, -1 if target not found</returns>
        static int Depth(TreeNode root, int target)
        {
            return DepthHelper(root, target, 0);
        }

        /// <summary>
        /// Helper method for Depth that recursively searches for target with current depth
        /// </summary>
        /// <param name="node">Current node being examined</param>
        /// <param name="target">The value to find the depth of</param>
        /// <param name="currentDepth">Current depth in the recursion</param>
        /// <returns>The depth of the target node, -1 if not found</returns>
        private static int DepthHelper(TreeNode node, int target, int currentDepth)
        {
            if (node == null)
                return -1; // Target not found in this branch

            if (node.Value == target)
                return currentDepth; // Found target at current depth

            // Search in left subtree
            int leftDepth = DepthHelper(node.Left, target, currentDepth + 1);
            if (leftDepth != -1)
                return leftDepth;

            // Search in right subtree
            int rightDepth = DepthHelper(node.Right, target, currentDepth + 1);
            return rightDepth;
        }

        /// <summary>
        /// Builds the teaching tree from lecture (Page 3 & 4) with root 38
        /// Tree structure:
        ///     38
        ///    /  \
        ///   27  43
        ///  /  \
        /// 3    9
        /// </summary>
        /// <returns>Root node of the teaching tree</returns>
        static TreeNode BuildTeachingTree()
        {
            TreeNode root = new TreeNode(38);

            TreeNode node27 = new TreeNode(27);
            TreeNode node43 = new TreeNode(43);
            TreeNode node3 = new TreeNode(3);
            TreeNode node9 = new TreeNode(9);

            root.Left = node27;
            root.Right = node43;

            node27.Left = node3;
            node27.Right = node9;

            return root;
        }

        /// <summary>
        /// Prints a list of integers in a formatted way
        /// </summary>
        /// <param name="list">The list to print</param>
        /// <param name="label">Description of what the list represents</param>
        static void PrintList(List<int> list, string label)
        {
            Console.Write($"{label}: ");
            for (int i = 0; i < list.Count; i++)
            {
                Console.Write(list[i]);
                if (i < list.Count - 1)
                    Console.Write(", ");
            }
            Console.WriteLine();
        }

        /// <summary>
        /// Main test harness for tree traversals and metrics
        /// Builds the teaching tree and verifies all operations against expected results
        /// </summary>
        static void Main(string[] args)
        {
            Console.WriteLine("🌳 Tree Traversals and Metrics - Lab 6 - Wilkerson");
            Console.WriteLine("==================================================\n");

            // Build the teaching tree from lecture
            TreeNode root = BuildTeachingTree();
            Console.WriteLine("Built teaching tree: 38 (root) with left 27 (children 3, 9) and right 43\n");

            // Test traversals
            List<int> inorderResult = new List<int>();
            List<int> preorderResult = new List<int>();
            List<int> postorderResult = new List<int>();

            Inorder(root, inorderResult);
            Preorder(root, preorderResult);
            Postorder(root, postorderResult);

            Console.WriteLine("📋 Tree Traversal Results:");
            Console.WriteLine("-------------------------");
            PrintList(inorderResult, "Inorder  ");
            PrintList(preorderResult, "Preorder ");
            PrintList(postorderResult, "Postorder");
            Console.WriteLine();

            // Expected results from lecture
            List<int> expectedInorder = new List<int> { 3, 27, 9, 38, 43 };
            List<int> expectedPreorder = new List<int> { 38, 27, 3, 9, 43 };
            List<int> expectedPostorder = new List<int> { 3, 9, 27, 43, 38 };

            // Verify traversal correctness
            bool traversalsCorrect = true;
            traversalsCorrect &= VerifyList(inorderResult, expectedInorder, "Inorder");
            traversalsCorrect &= VerifyList(preorderResult, expectedPreorder, "Preorder");
            traversalsCorrect &= VerifyList(postorderResult, expectedPostorder, "Postorder");

            Console.WriteLine($"Traversal Verification: {(traversalsCorrect ? "✅ ALL PASS" : "❌ FAILED")}");
            Console.WriteLine();

            // Test height calculation
            int treeHeight = Height(root);
            Console.WriteLine("📏 Tree Height (in edges):");
            Console.WriteLine("--------------------------");
            Console.WriteLine($"Height of tree: {treeHeight}");
            Console.WriteLine($"Expected: 2");
            Console.WriteLine($"Height Verification: {(treeHeight == 2 ? "✅ PASS" : "❌ FAIL")}");
            Console.WriteLine();

            // Test depth calculations
            Console.WriteLine("📐 Node Depths (in edges):");
            Console.WriteLine("--------------------------");
            int[] testNodes = { 38, 27, 43, 3, 9 };
            int[] expectedDepths = { 0, 1, 1, 2, 2 };

            bool depthsCorrect = true;
            for (int i = 0; i < testNodes.Length; i++)
            {
                int depth = Depth(root, testNodes[i]);
                bool correct = (depth == expectedDepths[i]);
                depthsCorrect &= correct;
                Console.WriteLine($"Depth of {testNodes[i]}: {depth} (Expected: {expectedDepths[i]}) {(correct ? "✅" : "❌")}");
            }

            Console.WriteLine($"Depth Verification: {(depthsCorrect ? "✅ ALL PASS" : "❌ FAILED")}");
            Console.WriteLine();

            // Final summary
            Console.WriteLine("🎯 Final Results:");
            Console.WriteLine("=================");
            Console.WriteLine($"Traversals: {(traversalsCorrect ? "✅ PASS" : "❌ FAIL")}");
            Console.WriteLine($"Height: {(treeHeight == 2 ? "✅ PASS" : "❌ FAIL")}");
            Console.WriteLine($"Depths: {(depthsCorrect ? "✅ PASS" : "❌ FAIL")}");

            if (traversalsCorrect && treeHeight == 2 && depthsCorrect)
            {
                Console.WriteLine("\n🎉 ALL TESTS PASSED! Results match lecture examples.");
            }
            else
            {
                Console.WriteLine("\n❌ Some tests failed. Please review the implementation.");
            }
        }

        /// <summary>
        /// Verifies that two lists contain the same elements in the same order
        /// </summary>
        /// <param name="actual">The list produced by the implementation</param>
        /// <param name="expected">The expected list from lecture examples</param>
        /// <param name="testName">Name of the test for error reporting</param>
        /// <returns>True if lists match, false otherwise</returns>
        static bool VerifyList(List<int> actual, List<int> expected, string testName)
        {
            if (actual.Count != expected.Count)
            {
                Console.WriteLine($"{testName} FAIL: Length mismatch. Expected {expected.Count}, got {actual.Count}");
                return false;
            }

            for (int i = 0; i < actual.Count; i++)
            {
                if (actual[i] != expected[i])
                {
                    Console.WriteLine($"{testName} FAIL: Position {i} - Expected {expected[i]}, got {actual[i]}");
                    return false;
                }
            }

            return true;
        }
    }
}
