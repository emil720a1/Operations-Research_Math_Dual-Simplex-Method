using DualSimplexApp;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== Dual Simplex Method Solver ===");

// Example Problem:
// Minimize Z = 3x1 + 2x2
// Subject to:
//  3x1 +  x2 >= 3
//  4x1 + 3x2 >= 6
//   x1 +  x2 <= 3
//   x1, x2 >= 0
//
// Convert to standard Dual Simplex form:
// Maximize Z' = -3x1 - 2x2
// Subject to constraints in <= form (multiplying >= constraints by -1):
// -3x1 - x2  <= -3
// -4x1 - 3x2 <= -6
//   x1 + x2  <= 3

double[] c = { -3, -2 }; // Coefficients of the objective function to be maximized

double[,] A = {
    { -3, -1 }, // constraint 1
    { -4, -3 }, // constraint 2
    {  1,  1 }  // constraint 3
};

double[] b = { -3, -6, 3 }; // Right-hand side

Console.WriteLine("\nSolving the following problem:");
Console.WriteLine("Maximize Z = -3x1 - 2x2");
Console.WriteLine("Subject to:");
Console.WriteLine(" -3x1 -  x2 <= -3");
Console.WriteLine(" -4x1 - 3x2 <= -6");
Console.WriteLine("   x1 +  x2 <=  3");
Console.WriteLine("\nBuilding initial tableau...");

var solver = new DualSimplexSolver();
var tableau = solver.BuildInitialTableau(c, A, b);

solver.Solve(tableau);

Console.WriteLine("Execution finished. Press any key to exit.");
