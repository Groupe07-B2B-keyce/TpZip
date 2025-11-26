using System;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class HuffmanCompressor
{
    private Dictionary<char, string> codes = new Dictionary<char, string>();
    private HuffmanNode root;

    //===============================================================
    //            1. Construire l'arbre Huffman
    //===============================================================
    private void BuildTree(string text)
    {
        var frequency = text.GroupBy(c => c)
                            .ToDictionary(g => g.Key, g => g.Count());

        var nodes = new List<HuffmanNode>();

        foreach (var entry in frequency)
        {
            nodes.Add(new HuffmanNode()
            {
                Character = entry.Key,
                Frequency = entry.Value
            });
        }

        while (nodes.Count > 1)
        {
            var ordered = nodes.OrderBy(n => n.Frequency).ToList();

            HuffmanNode left = ordered[0];
            HuffmanNode right = ordered[1];

            HuffmanNode parent = new HuffmanNode()
            {
                Character = '*',
                Frequency = left.Frequency + right.Frequency,
                Left = left,
                Right = right
            };

            nodes.Remove(left);
            nodes.Remove(right);
            nodes.Add(parent);
        }

        root = nodes.First();
        codes.Clear();
        GenerateCodes(root, "");
    }

    //===============================================================
    //            2. Générer les codes binaires à partir de l'arbre
    //===============================================================
    private void GenerateCodes(HuffmanNode node, string code)
    {
        if (node == null) return;

        if (node.IsLeaf)
        {
            codes[node.Character] = code;
        }

        GenerateCodes(node.Left, code + "0");
        GenerateCodes(node.Right, code + "1");
    }

    //===============================================================
    //            3. Compression
    //===============================================================
    public string Compress(string input, Action<int> progressCallback = null)
    {
        BuildTree(input);

        string encoded = "";
        int total = input.Length;
        int count = 0;

        foreach (char c in input)
        {
            encoded += codes[c];
            count++;
            progressCallback?.Invoke((count * 100) / total);
        }

        return encoded;
    }

    //===============================================================
    //            4. Décompression
    //===============================================================
    public string Decompress(string encoded, Action<int> progressCallback = null)
    {
        string output = "";
        int total = encoded.Length;
        int count = 0;

        HuffmanNode current = root;
        foreach (char bit in encoded)
        {
            if (bit == '0') current = current.Left;
            else current = current.Right;

            if (current.IsLeaf)
            {
                output += current.Character;
                current = root;
            }

            count++;
            progressCallback?.Invoke((count * 100) / total);
        }

        return output;
    }
}

