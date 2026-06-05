using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using DualSimplexWpf.Models;
using DualSimplexWpf.Services;
using DualSimplexWpf.Utils;

namespace DualSimplexWpf.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly DualSimplexSolverService _solverService = new();

    private int _numVariables = 2;
    private int _numConstraints = 3;
    private DataTable? _matrixA;
    private DataTable? _vectorB;
    private DataTable? _vectorC;
    private string _errorMessage = string.Empty;
    private ObservableCollection<SimplexIteration> _iterations = new();

    public int NumVariables
    {
        get => _numVariables;
        set { _numVariables = value; OnPropertyChanged(); }
    }

    public int NumConstraints
    {
        get => _numConstraints;
        set { _numConstraints = value; OnPropertyChanged(); }
    }

    public DataTable? MatrixA
    {
        get => _matrixA;
        set { _matrixA = value; OnPropertyChanged(); }
    }

    public DataTable? VectorB
    {
        get => _vectorB;
        set { _vectorB = value; OnPropertyChanged(); }
    }

    public DataTable? VectorC
    {
        get => _vectorC;
        set { _vectorC = value; OnPropertyChanged(); }
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set { _errorMessage = value; OnPropertyChanged(); }
    }

    public ObservableCollection<SimplexIteration> Iterations
    {
        get => _iterations;
        set { _iterations = value; OnPropertyChanged(); }
    }

    public ICommand GenerateGridCommand { get; }
    public ICommand CalculateCommand { get; }

    public MainViewModel()
    {
        GenerateGridCommand = new RelayCommand(_ => GenerateGrids());
        CalculateCommand = new RelayCommand(_ => Calculate(), _ => CanCalculate());
    }

    private void GenerateGrids()
    {
        ErrorMessage = string.Empty;
        Iterations.Clear();

        if (NumVariables <= 0 || NumConstraints <= 0)
        {
            ErrorMessage = "Dimensions must be greater than 0.";
            return;
        }

        MatrixA = new DataTable();
        for (int j = 0; j < NumVariables; j++)
            MatrixA.Columns.Add($"x{j + 1}", typeof(double));

        for (int i = 0; i < NumConstraints; i++)
        {
            var row = MatrixA.NewRow();
            for (int j = 0; j < NumVariables; j++) row[j] = 0.0;
            MatrixA.Rows.Add(row);
        }

        VectorB = new DataTable();
        VectorB.Columns.Add("b", typeof(double));
        for (int i = 0; i < NumConstraints; i++)
        {
            var row = VectorB.NewRow();
            row[0] = 0.0;
            VectorB.Rows.Add(row);
        }

        VectorC = new DataTable();
        for (int j = 0; j < NumVariables; j++)
            VectorC.Columns.Add($"x{j + 1}", typeof(double));

        var rowC = VectorC.NewRow();
        for (int j = 0; j < NumVariables; j++) rowC[j] = 0.0;
        VectorC.Rows.Add(rowC);
    }

    private bool CanCalculate()
    {
        return MatrixA != null && VectorB != null && VectorC != null &&
               MatrixA.Rows.Count == NumConstraints && VectorB.Rows.Count == NumConstraints &&
               VectorC.Rows.Count > 0;
    }

    private void Calculate()
    {
        ErrorMessage = string.Empty;
        Iterations.Clear();

        try
        {
            double[,] A = new double[NumConstraints, NumVariables];
            double[] b = new double[NumConstraints];
            double[] c = new double[NumVariables];

            for (int i = 0; i < NumConstraints; i++)
            {
                b[i] = Convert.ToDouble(VectorB!.Rows[i][0]);
                for (int j = 0; j < NumVariables; j++)
                {
                    A[i, j] = Convert.ToDouble(MatrixA!.Rows[i][j]);
                }
            }

            for (int j = 0; j < NumVariables; j++)
            {
                c[j] = Convert.ToDouble(VectorC!.Rows[0][j]);
            }

            var results = _solverService.Solve(c, A, b);
            
            foreach (var iteration in results)
            {
                Iterations.Add(iteration);
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error during calculation: {ex.Message}";
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
