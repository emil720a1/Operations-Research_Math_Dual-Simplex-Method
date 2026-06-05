using System.Data;

namespace DualSimplexWpf.Models;

public class SimplexIteration
{
    public int IterationNumber { get; set; }
    public string HeaderMessage { get; set; } = string.Empty;
    public DataTable Tableau { get; set; } = new();
    
    // Original Data before conversion to DataTable
    public double[,] Data { get; set; }
    public int NumRows { get; set; }
    public int NumCols { get; set; }
    public int[] Basis { get; set; }

    public SimplexIteration(double[,] data, int[] basis, string headerMessage, int iterationNumber)
    {
        NumRows = data.GetLength(0);
        NumCols = data.GetLength(1);
        Data = new double[NumRows, NumCols];
        Array.Copy(data, Data, data.Length);
        
        Basis = new int[basis.Length];
        Array.Copy(basis, Basis, basis.Length);

        HeaderMessage = headerMessage;
        IterationNumber = iterationNumber;
        PopulateDataTable();
    }

    private void PopulateDataTable()
    {
        Tableau = new DataTable();
        
        int numConstraints = NumRows - 1;
        int numVariables = NumCols - 1 - numConstraints;

        // Create Columns
        Tableau.Columns.Add("Basis", typeof(string));
        for (int j = 0; j < numVariables; j++)
        {
            Tableau.Columns.Add($"x{j + 1}", typeof(double));
        }
        for (int k = 0; k < numConstraints; k++)
        {
            Tableau.Columns.Add($"s{k + 1}", typeof(double));
        }
        Tableau.Columns.Add("RHS", typeof(double));

        // Create Rows
        for (int i = 0; i < NumRows; i++)
        {
            var row = Tableau.NewRow();
            
            // Name of the basis variable
            if (i < numConstraints)
            {
                int basisIndex = Basis[i];
                row["Basis"] = basisIndex < numVariables ? $"x{basisIndex + 1}" : $"s{basisIndex - numVariables + 1}";
            }
            else
            {
                row["Basis"] = "Z";
            }

            for (int j = 0; j < NumCols; j++)
            {
                string colName = j < numVariables ? $"x{j + 1}" : 
                                 j < NumCols - 1 ? $"s{j - numVariables + 1}" : "RHS";

                row[colName] = Math.Round(Data[i, j], 3);
            }
            Tableau.Rows.Add(row);
        }
    }
}
