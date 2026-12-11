using System.Collections;

public static class Recursion
{
    /// <summary>
    /// #############
    /// # Problem 1 #
    /// #############
    /// Using recursion, find the sum of 1^2 + 2^2 + 3^2 + ... + n^2
    /// and return it.  Remember to both express the solution
    /// in terms of recursive call on a smaller problem and
    /// to identify a base case (terminating case).  If the value of
    /// n &lt;= 0, just return 0.   A loop should not be used.
    /// </summary>
    public static int SumSquaresRecursive(int n)
    {
        // Base case: nothing left to add
        if (n <= 0)
            return 0;

        // Smaller problem: n^2 plus the sum of squares up to n-1
        return n * n + SumSquaresRecursive(n - 1);
    }

    /// <summary>
    /// #############
    /// # Problem 2 #
    /// #############
    /// Using recursion, insert permutations of length
    /// 'size' from a list of 'letters' into the results list.
    /// </summary>
    public static void PermutationsChoose(List<string> results, string letters, int size, string word = "")
    {
        // Base case: the word reached the requested size
        if (word.Length == size)
        {
            results.Add(word);
            return;
        }

        // Pick each remaining letter once, then recurse with the letters left over
        for (int i = 0; i < letters.Length; i++)
        {
            string remaining = letters.Remove(i, 1);
            PermutationsChoose(results, remaining, size, word + letters[i]);
        }
    }

    /// <summary>
    /// #############
    /// # Problem 3 #
    /// #############
    /// Count the ways to climb s stairs taking 1, 2, or 3 steps at a time,
    /// using memoization so large values of s can be computed.
    /// </summary>
    public static decimal CountWaysToClimb(int s, Dictionary<int, decimal>? remember = null)
    {
        // Base Cases
        if (s == 0)
            return 0;
        if (s == 1)
            return 1;
        if (s == 2)
            return 2;
        if (s == 3)
            return 4;

        // Create the memo dictionary on the first call
        remember ??= new Dictionary<int, decimal>();

        // If this value was already calculated, reuse it
        if (remember.ContainsKey(s))
            return remember[s];

        // Solve using recursion, passing the same dictionary down
        decimal ways = CountWaysToClimb(s - 1, remember)
                     + CountWaysToClimb(s - 2, remember)
                     + CountWaysToClimb(s - 3, remember);

        // Save the result before returning
        remember[s] = ways;
        return ways;
    }

    /// <summary>
    /// #############
    /// # Problem 4 #
    /// #############
    /// Using recursion, insert all possible binary strings for a given
    /// pattern (containing * wildcards) into the results list.
    /// </summary>
    public static void WildcardBinary(string pattern, List<string> results)
    {
        int index = pattern.IndexOf('*');

        // Base case: no wildcards left, the pattern is a finished binary string
        if (index == -1)
        {
            results.Add(pattern);
            return;
        }

        // Replace the first * with 0, then with 1, and recurse on each
        string before = pattern[..index];
        string after = pattern[(index + 1)..];
        WildcardBinary(before + "0" + after, results);
        WildcardBinary(before + "1" + after, results);
    }

    /// <summary>
    /// #############
    /// # Problem 5 #
    /// #############
    /// Use recursion to insert all paths that start at (0,0) and end at the
    /// 'end' square into the results list.
    /// </summary>
    public static void SolveMaze(List<string> results, Maze maze, int x = 0, int y = 0, List<ValueTuple<int, int>>? currPath = null)
    {
        // If this is the first time running the function, then we need
        // to initialize the currPath list.
        if (currPath == null)
        {
            currPath = new List<ValueTuple<int, int>>();
        }

        // Step onto the current square
        currPath.Add((x, y));

        if (maze.IsEnd(x, y))
        {
            // Base case: reached the end, save a copy of this path
            results.Add(currPath.AsString());
        }
        else
        {
            // Try each direction: right, left, down, up
            if (maze.IsValidMove(currPath, x + 1, y))
                SolveMaze(results, maze, x + 1, y, currPath);
            if (maze.IsValidMove(currPath, x - 1, y))
                SolveMaze(results, maze, x - 1, y, currPath);
            if (maze.IsValidMove(currPath, x, y + 1))
                SolveMaze(results, maze, x, y + 1, currPath);
            if (maze.IsValidMove(currPath, x, y - 1))
                SolveMaze(results, maze, x, y - 1, currPath);
        }

        // Backtrack: step off this square so other paths can use it
        currPath.RemoveAt(currPath.Count - 1);
    }
}