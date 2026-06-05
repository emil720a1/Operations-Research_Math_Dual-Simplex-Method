using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace DualSimplexAvalonia.Models;

public partial class DataCell : ObservableObject
{
    [ObservableProperty] private string _value = "0";
    [ObservableProperty] private bool _isPivotElement;
    [ObservableProperty] private bool _isPivotRow;
    [ObservableProperty] private bool _isPivotCol;
}

public class DataRowData
{
    public ObservableCollection<DataCell> Cells { get; } = [];
}

public record SimplexTableauState(
    int IterationNumber,
    string HeaderMessage,
    ObservableCollection<string> Columns,
    ObservableCollection<DataRowData> Rows,
    int? PivotRowIndex,
    int? PivotColIndex,
    string StepExplanation
);
