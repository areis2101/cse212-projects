public class Node
{
    public int Data { get; set; }
    public Node? Right { get; private set; }
    public Node? Left { get; private set; }

    public Node(int data)
    {
        this.Data = data;
    }

    public void Insert(int value)
    {
        // Problem 1: if the value is already here, don't add it again
        if (value == Data)
            return;

        if (value < Data)
        {
            // Insert to the left
            if (Left is null)
                Left = new Node(value);
            else
                Left.Insert(value);
        }
        else
        {
            // Insert to the right
            if (Right is null)
                Right = new Node(value);
            else
                Right.Insert(value);
        }
    }

    public bool Contains(int value)
    {
        // Problem 2
        // Found it in this node
        if (value == Data)
            return true;

        if (value < Data)
        {
            // Smaller: look on the left
            if (Left is null)
                return false;           // nothing on the left, so it's not in the tree
            else
                return Left.Contains(value);   // ask the left child to search
        }
        else
        {
            // Bigger: look on the right
            if (Right is null)
                return false;           // nothing on the right, so it's not in the tree
            else
                return Right.Contains(value);  // ask the right child to search
        }
    }

    public int GetHeight()
    {
        // Problem 4
        // Height of each side (0 if the side is empty)
        int leftHeight = Left is null ? 0 : Left.GetHeight();
        int rightHeight = Right is null ? 0 : Right.GetHeight();

        // 1 (this node) + the taller side
        return 1 + Math.Max(leftHeight, rightHeight);
    }
}