using System;
using System.Text;

namespace DualSimplexAvalonia.Services;

public static class MathFormulationBuilder
{
    public static string GenerateModelString(double[] c, double[,] A, double[] b)
    {
        var sb = new StringBuilder();
        int numVariables = c.Length;
        int numConstraints = b.Length;

        // 1. Objective Function
        sb.AppendLine("Цільова функція:");
        sb.Append("Z = ");
        sb.Append(FormatLinearCombination(c));
        sb.AppendLine(" -> max\n");

        // 2. Constraints
        sb.AppendLine("Обмеження:");
        for (int i = 0; i < numConstraints; i++)
        {
            double[] rowA = new double[numVariables];
            for (int j = 0; j < numVariables; j++)
            {
                rowA[j] = A[i, j];
            }
            
            sb.Append(FormatLinearCombination(rowA));
            sb.AppendLine($" ≤ {b[i]:0.###}");
        }

        // 3. Non-negativity constraints
        sb.AppendLine();
        for (int j = 0; j < numVariables; j++)
        {
            sb.Append($"x{GetSubscript(j + 1)}");
            if (j < numVariables - 1) sb.Append(", ");
        }
        sb.AppendLine(" ≥ 0");

        return sb.ToString();
    }

    private static string FormatLinearCombination(double[] coefficients)
    {
        var sb = new StringBuilder();
        bool isFirstNonZero = true;

        for (int i = 0; i < coefficients.Length; i++)
        {
            double val = coefficients[i];
            
            // Skip zeros entirely
            if (Math.Abs(val) < 1e-9) continue;

            if (val > 0)
            {
                if (!isFirstNonZero) sb.Append(" + ");
            }
            else
            {
                if (isFirstNonZero) sb.Append("-");
                else sb.Append(" - ");
            }

            double absVal = Math.Abs(val);
            
            // Do not print '1' if it's the coefficient, unless it's exactly 1 and we want to print just x
            if (Math.Abs(absVal - 1.0) > 1e-9)
            {
                sb.Append(absVal.ToString("0.###"));
            }

            sb.Append($"x{GetSubscript(i + 1)}");
            isFirstNonZero = false;
        }

        if (isFirstNonZero) return "0"; // All coefficients were 0

        return sb.ToString();
    }

    private static string GetSubscript(int number)
    {
        string numStr = number.ToString();
        var sb = new StringBuilder();
        foreach (char c in numStr)
        {
            sb.Append(c switch
            {
                '0' => '₀',
                '1' => '₁',
                '2' => '₂',
                '3' => '₃',
                '4' => '₄',
                '5' => '₅',
                '6' => '₆',
                '7' => '₇',
                '8' => '₈',
                '9' => '₉',
                _ => c
            });
        }
        return sb.ToString();
    }
}
