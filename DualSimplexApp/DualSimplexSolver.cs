namespace DualSimplexApp;

/// <summary>
/// Contains the logic for running the Dual Simplex algorithm.
/// </summary>
public class DualSimplexSolver
{
    /// <summary>
    /// Builds the initial simplex tableau from standard maximization form parameters.
    /// Assumes Maximize Z = cx, subject to Ax <= b.
    /// To be dual feasible, all coefficients in c should be <= 0.
    /// </summary>
    public SimplexTableau BuildInitialTableau(double[] c, double[,] A, double[] b)
    {
        int numVariables = c.Length;
        int numConstraints = b.Length;
        
        var tableau = new SimplexTableau(numConstraints, numVariables);
        
        // Fill matrix A and slack variables
        for (int i = 0; i < numConstraints; i++)
        {
            for (int j = 0; j < numVariables; j++)
            {
                tableau.Data[i, j] = A[i, j];
            }
            tableau.Data[i, numVariables + i] = 1.0; // identity matrix for slack variables
            tableau.Data[i, tableau.NumCols - 1] = b[i]; // RHS
        }
        
        // Fill the objective function row (Z-row)
        // Z - cx = 0, so coefficients are -c_j. 
        // For dual feasibility, -c_j >= 0.
        for (int j = 0; j < numVariables; j++)
        {
            tableau.Data[numConstraints, j] = -c[j];
        }
        
        tableau.Data[numConstraints, tableau.NumCols - 1] = 0.0; // Initial Z value
        
        return tableau;
    }
    
    /// <summary>
    /// Solves the linear programming problem using the Dual Simplex method.
    /// </summary>
    public void Solve(SimplexTableau tableau)
    {
        int iteration = 1;
        while (true)
        {
            Console.WriteLine($"\n--- Iteration {iteration} ---");
            tableau.Print();
            
            // Step 1: Find Pivot Row (leaving variable)
            // Look for the most negative RHS value
            int pivotRow = -1;
            double minRHS = 0.0;
            
            for (int i = 0; i < tableau.NumRows - 1; i++)
            {
                if (tableau.Data[i, tableau.NumCols - 1] < minRHS - 1e-9) // Added epsilon for precision
                {
                    minRHS = tableau.Data[i, tableau.NumCols - 1];
                    pivotRow = i;
                }
            }
            
            // If there's no negative RHS, then we've reached the optimal solution
            if (pivotRow == -1)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Optimal solution found! No negative values in the RHS column.");
                Console.ResetColor();
                PrintSolution(tableau);
                break;
            }
            
            Console.WriteLine($"Pivot Row (leaving basic variable index {tableau.Basis[pivotRow]}): Row {pivotRow} (RHS = {minRHS:0.##})");
            
            // Step 2: Find Pivot Column (entering variable)
            // Use ratio test: min(|Z_j / a_rj|) for a_rj < 0
            int pivotCol = -1;
            double minRatio = double.MaxValue;
            
            for (int j = 0; j < tableau.NumCols - 1; j++)
            {
                double a_rj = tableau.Data[pivotRow, j];
                if (a_rj < -1e-9)
                {
                    double z_j = tableau.Data[tableau.NumRows - 1, j];
                    double ratio = Math.Abs(z_j / a_rj);
                    
                    if (ratio < minRatio)
                    {
                        minRatio = ratio;
                        pivotCol = j;
                    }
                }
            }
            
            if (pivotCol == -1)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("The problem is infeasible: no negative entries in the pivot row the can be used for the ratio test.");
                Console.ResetColor();
                break;
            }
            
            Console.WriteLine($"Pivot Column (entering variable index {pivotCol}): Column {pivotCol} (Ratio = {minRatio:0.##})");
            
            // Step 3: Perform Gauss-Jordan elimination on the pivot element
            double pivotElement = tableau.Data[pivotRow, pivotCol];
            Console.WriteLine($"Pivot Element: {pivotElement:0.##}");
            
            // Divide pivot row by pivot element
            for (int j = 0; j < tableau.NumCols; j++)
            {
                tableau.Data[pivotRow, j] /= pivotElement;
            }
            
            // Eliminate other entries in the pivot column
            for (int i = 0; i < tableau.NumRows; i++)
            {
                if (i != pivotRow)
                {
                    double factor = tableau.Data[i, pivotCol];
                    for (int j = 0; j < tableau.NumCols; j++)
                    {
                        tableau.Data[i, j] -= factor * tableau.Data[pivotRow, j];
                    }
                }
            }
            
            // Update Basis array
            tableau.Basis[pivotRow] = pivotCol;
            iteration++;
        }
    }
    
    private void PrintSolution(SimplexTableau tableau)
    {
        int numConstraints = tableau.NumRows - 1;
        int numVariables = tableau.NumCols - 1 - numConstraints;
        
        double[] solution = new double[numVariables];
        
        for (int i = 0; i < numConstraints; i++)
        {
            if (tableau.Basis[i] < numVariables) // Checking if it is an original decision variable
            {
                solution[tableau.Basis[i]] = tableau.Data[i, tableau.NumCols - 1];
            }
        }
        
        Console.WriteLine("\n=== Optimization Result ===");
        for (int j = 0; j < numVariables; j++)
        {
            Console.WriteLine($"x{j + 1} = {solution[j]:0.##}");
        }
        
        double zValue = tableau.Data[tableau.NumRows - 1, tableau.NumCols - 1];
        Console.WriteLine($"Optimal Value (Z) = {zValue:0.##}");
        Console.WriteLine("===========================\n");
    }
}
