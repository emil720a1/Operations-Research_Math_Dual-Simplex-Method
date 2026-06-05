using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using DualSimplexAvalonia.Models;

namespace DualSimplexAvalonia.Services;

public class DualSimplexSolverService
{
    public IEnumerable<SimplexTableauState> Solve(double[] c, double[,] A, double[] b)
    {
        int numVariables = c.Length;
        int numConstraints = b.Length;
        int numRows = numConstraints + 1;
        int numCols = numVariables + numConstraints + 1;
        
        double[,] data = new double[numRows, numCols];
        int[] basis = new int[numConstraints];

        for (int j = 0; j < numVariables; j++)
        {
            if (c[j] > 0)
                throw new InvalidOperationException("Об'єктивна функція має бути двоїсто допустимою (всі c_j <= 0 для фіктивної максимізації).");
        }
        
        // Build Initial Tableau
        for (int i = 0; i < numConstraints; i++)
        {
            basis[i] = numVariables + i;
            for (int j = 0; j < numVariables; j++) data[i, j] = A[i, j];
            data[i, numVariables + i] = 1.0;
            data[i, numCols - 1] = b[i];
        }

        for (int j = 0; j < numVariables; j++)
            data[numConstraints, j] = -c[j];

        int iterationCount = 0;
        
        yield return CreateState(data, basis, "Початкова симплекс-таблиця", iterationCount, numConstraints, numVariables, null, null, 
            "Сформовано початкову двоїсту симплекс-таблицю. " +
            "Всі значення Z-рядка (цільової функції) є невід'ємними, тому таблиця є двоїсто допустимою. " +
            "Алгоритм шукатиме від'ємні значення у стовпці RHS (вільних членів) для досягнення прямої допустимості.");

        while (true)
        {
            iterationCount++;
            var explanation = new StringBuilder();
            
            // Step 1: Find Pivot Row
            int pivotRow = -1;
            double minRHS = 0.0;
            
            for (int i = 0; i < numConstraints; i++)
            {
                if (data[i, numCols - 1] < minRHS - 1e-9)
                {
                    minRHS = data[i, numCols - 1];
                    pivotRow = i;
                }
            }

            if (pivotRow == -1)
            {
                yield return CreateState(data, basis, "🔥 Оптимальний розв'язок знайдено", iterationCount, numConstraints, numVariables, null, null, 
                    "Всі значення RHS ≥ 0. Оптимальний розв'язок успішно знайдено!");
                break;
            }

            string leavingVar = basis[pivotRow] < numVariables ? $"x{basis[pivotRow] + 1}" : $"s{basis[pivotRow] - numVariables + 1}";
            explanation.AppendLine($"[1] Перевірка RHS (стовпець розв'язків):");
            explanation.AppendLine($"Найбільш від'ємне значення у стовпці RHS дорівнює {minRHS:0.###} (рядок {pivotRow}).");
            explanation.AppendLine($"Отже, базова змінна {leavingVar} залишає базис.\n");

            // Step 2: Find Pivot Column
            int pivotCol = -1;
            double minRatio = double.MaxValue;
            explanation.AppendLine($"[2] Симплекс-відношення (для від'ємних елементів у рядку {pivotRow}):");
            
            bool foundNegative = false;
            for (int j = 0; j < numCols - 1; j++)
            {
                double a_rj = data[pivotRow, j];
                if (a_rj < -1e-9)
                {
                    foundNegative = true;
                    double z_j = data[numRows - 1, j];
                    double ratio = Math.Abs(z_j / a_rj);
                    
                    string colVar = j < numVariables ? $"x{j + 1}" : $"s{j - numVariables + 1}";
                    explanation.AppendLine($"  Стовпець {colVar}: Δj / |a_ij| = {z_j:0.###} / |{a_rj:0.###}| = {ratio:0.###}");

                    if (ratio < minRatio)
                    {
                        minRatio = ratio;
                        pivotCol = j;
                    }
                }
            }

            if (pivotCol == -1 || !foundNegative)
            {
                throw new InvalidOperationException("Задача не має допустимих розв'язків (відсутні від'ємні елементи для симплекс-відношення).");
            }

            string enteringVar = pivotCol < numVariables ? $"x{pivotCol + 1}" : $"s{pivotCol - numVariables + 1}";
            double pivotElement = data[pivotRow, pivotCol];

            explanation.AppendLine($"Мінімальне відношення дорівнює {minRatio:0.###} (стовпець {pivotCol}).");
            explanation.AppendLine($"Отже, змінна {enteringVar} входить до базису.");
            explanation.AppendLine($"Опорний елемент: {pivotElement:0.###} (рядок {pivotRow}, стовпець {pivotCol}).\n");

            string stepDetails = $"Ітерація {iterationCount}: Рядок {pivotRow} (-{leavingVar}), Стовпець {pivotCol} (+{enteringVar})";

            // Step 3: Gauss-Jordan elimination math explanation
            explanation.AppendLine($"[3] Перерахунок таблиці (Метод Гауса-Жордана):");
            explanation.AppendLine($"  Новий рядок {pivotRow} = Старий рядок {pivotRow} / ({pivotElement:0.###})");
            
            for (int i = 0; i < numRows; i++)
            {
                if (i != pivotRow)
                {
                    double factor = data[i, pivotCol];
                    explanation.AppendLine($"  Новий рядок {i} = Старий рядок {i} - ({factor:0.###}) * Новий рядок {pivotRow}");
                }
            }

            // Yield state showing the selected pivot
            yield return CreateState(data, basis, stepDetails, iterationCount, numConstraints, numVariables, pivotRow, pivotCol, explanation.ToString());

            // Actually perform elimination
            for (int j = 0; j < numCols; j++)
                data[pivotRow, j] /= pivotElement;

            for (int i = 0; i < numRows; i++)
            {
                if (i != pivotRow)
                {
                    double factor = data[i, pivotCol];
                    for (int j = 0; j < numCols; j++)
                        data[i, j] -= factor * data[pivotRow, j];
                }
            }

            basis[pivotRow] = pivotCol;
        }
    }

    private static SimplexTableauState CreateState(
        double[,] data, int[] basis, string message, int iteration, 
        int numConstraints, int numVariables, int? pivotRowIndex, int? pivotColIndex, string explanation)
    {
        int numRows = data.GetLength(0);
        int numCols = data.GetLength(1);

        ObservableCollection<string> cols = ["Basis"];
        for (int j = 0; j < numVariables; j++) cols.Add($"x{j + 1}");
        for (int k = 0; k < numConstraints; k++) cols.Add($"s{k + 1}");
        cols.Add("RHS");

        ObservableCollection<DataRowData> rows = [];
        for (int i = 0; i < numRows; i++)
        {
            var rowData = new DataRowData();
            
            string basisVar = i < numConstraints 
                ? (basis[i] < numVariables ? $"x{basis[i] + 1}" : $"s{basis[i] - numVariables + 1}") 
                : "Z";
            
            rowData.Cells.Add(new DataCell { Value = basisVar });

            for (int j = 0; j < numCols; j++)
            {
                bool isPivot = pivotRowIndex == i && pivotColIndex == j;
                bool isPivotRow = pivotRowIndex == i;
                bool isPivotCol = pivotColIndex == j;

                rowData.Cells.Add(new DataCell 
                { 
                    Value = data[i, j].ToString("0.###"),
                    IsPivotElement = isPivot,
                    IsPivotRow = isPivotRow,
                    IsPivotCol = isPivotCol
                });
            }
            
            rows.Add(rowData);
        }

        return new SimplexTableauState(iteration, message, cols, rows, pivotRowIndex, pivotColIndex, explanation);
    }
}
