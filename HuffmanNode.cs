using System;

public class HuffmanNode
{
    public char Character;
    public int Frequency;
    public HuffmanNode Left;
    public HuffmanNode Right;

    public bool IsLeaf => Left == null && Right == null;
}
