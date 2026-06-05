namespace DualSimplexApp;

/// <summary>
/// Model for storing the state of the simplex tableau.
/// </summary>
public class SimplexTableau
{
    public double[,] Data { get; set; }
    public int NumRows { get; set; }
    public int NumCols { get; set; }
    public int[] Basis { get; set; }

    public SimplexTableau(int numConstraints, int numVariables)
    {
        NumRows = numConstraints + 1; // +1 for the objective function row
        NumCols = numVariables + numConstraints + 1; // variables + slacks + RHS
        Data = new double[NumRows, NumCols];
        Basis = new int[numConstraints];
        
        // Initialize basis with slack variables
        for (int i = 0; i < numConstraints; i++)
        {
            Basis[i] = numVariables + i;
        }
    }

    /// <summary>
    /// Prints the current tableau to the console.
    /// </summary>
    public void Print()
    {
        var prevColor = Console.ForegroundColor;
        Console.WriteLine(new string('-', 10 * NumCols));
        
        // Print column headers
        for (int j = 0; j < NumCols - 1; j++)
        {
            Console.Write($"{(j < NumCols - 1 - NumRows + 1 ? "x" + (j + 1) : "s" + (j - (NumCols - 1 - NumRows + 1) + 1)),9} ");
        }
        Console.WriteLine($"{"RHS",9}");

        for (int i = 0; i < NumRows; i++)
        {
            if (i == NumRows - 1)
            {
                Console.WriteLine(new string('-', 10 * NumCols));
            }

            for (int j = 0; j < NumCols; j++)
            {
                Console.ForegroundColor = Math.Abs(Data[i, j]) < 1e-9 ? ConsoleColor.DarkGray : prevColor;
                Console.Write($"{Data[i, j],9:0.##} ");
            }
            Console.WriteLine();
        }
        
        Console.ForegroundColor = prevColor;
        Console.WriteLine(new string('-', 10 * NumCols));
        
        Console.Write("Basis: ");
        for (int i = 0; i < Basis.Length; i++)
        {
            int basisIndex = Basis[i];
            string varName = basisIndex < NumCols - 1 - NumRows + 1 ? $"x{basisIndex + 1}" : $"s{basisIndex - (NumCols - 1 - NumRows + 1) + 1}";
            Console.Write($"{varName} ");
        }
        Console.WriteLine();
        Console.WriteLine();
    }
}
