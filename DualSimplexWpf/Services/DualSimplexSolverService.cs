using System;
using System.Collections.Generic;
using DualSimplexWpf.Models;

namespace DualSimplexWpf.Services;

public class DualSimplexSolverService
{
    public List<SimplexIteration> Solve(double[] c, double[,] A, double[] b)
    {
        var iterations = new List<SimplexIteration>();

        int numVariables = c.Length;
        int numConstraints = b.Length;
        int numRows = numConstraints + 1;
        int numCols = numVariables + numConstraints + 1;
        
        double[,] data = new double[numRows, numCols];
        int[] basis = new int[numConstraints];

        // Ensure Dual Feasibility
        // According to Dual Simplex method, checking if all c_j <= 0 (if standard maximization)
        for (int j = 0; j < numVariables; j++)
        {
            if (c[j] > 0)
            {
                throw new InvalidOperationException("The objective function must be dual feasible (all c_j <= 0 for maximization).");
            }
        }
        
        // Build Initial Tableau
        for (int i = 0; i < numConstraints; i++)
        {
            basis[i] = numVariables + i;
            for (int j = 0; j < numVariables; j++)
            {
                data[i, j] = A[i, j];
            }
            data[i, numVariables + i] = 1.0;
            data[i, numCols - 1] = b[i];
        }

        for (int j = 0; j < numVariables; j++)
        {
            data[numConstraints, j] = -c[j];
        }

        int iterationCount = 0;
        iterations.Add(new SimplexIteration(data, basis, "Initial Tableau", iterationCount));

        // Solve loop
        while (true)
        {
            iterationCount++;
            
            // Step 1: Find Pivot Row
            int pivotRow = -1;
            double minRHS = 0.0;
            
            for (int i = 0; i < numConstraints; i++)
            {
                if (data[i, numCols - 1] < minRHS - 1e-9) // Added epsilon for precision
                {
                    minRHS = data[i, numCols - 1];
                    pivotRow = i;
                }
            }

            if (pivotRow == -1)
            {
                // Optimal Solution
                iterations.Add(new SimplexIteration(data, basis, "Optimal solution found. All RHS elements are non-negative.", iterationCount));
                break;
            }

            // Step 2: Find Pivot Column
            int pivotCol = -1;
            double minRatio = double.MaxValue;
            
            for (int j = 0; j < numCols - 1; j++)
            {
                double a_rj = data[pivotRow, j];
                if (a_rj < -1e-9)
                {
                    double z_j = data[numRows - 1, j];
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
                throw new InvalidOperationException("The problem has no feasible solution (infeasible state reached).");
            }

            string leavingVar = basis[pivotRow] < numVariables ? $"x{basis[pivotRow] + 1}" : $"s{basis[pivotRow] - numVariables + 1}";
            string enteringVar = pivotCol < numVariables ? $"x{pivotCol + 1}" : $"s{pivotCol - numVariables + 1}";

            string stepDetails = $"Pivot Row: {pivotRow} (Variable leaving: {leavingVar}), " +
                                 $"Pivot Col: {pivotCol} (Variable entering: {enteringVar}), " +
                                 $"Pivot Element: {data[pivotRow, pivotCol]:0.###}";

            // Add intermediate step identifying pivots
            iterations.Add(new SimplexIteration(data, basis, stepDetails, iterationCount));

            // Step 3: Gauss-Jordan elimination
            double pivotElement = data[pivotRow, pivotCol];
            for (int j = 0; j < numCols; j++)
            {
                data[pivotRow, j] /= pivotElement;
            }

            for (int i = 0; i < numRows; i++)
            {
                if (i != pivotRow)
                {
                    double factor = data[i, pivotCol];
                    for (int j = 0; j < numCols; j++)
                    {
                        data[i, j] -= factor * data[pivotRow, j];
                    }
                }
            }

            basis[pivotRow] = pivotCol;
        }

        return iterations;
    }
}
