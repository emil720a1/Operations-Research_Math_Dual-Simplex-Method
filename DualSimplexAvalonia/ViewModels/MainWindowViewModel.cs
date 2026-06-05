using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DualSimplexAvalonia.Models;
using DualSimplexAvalonia.Services;

namespace DualSimplexAvalonia.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly DualSimplexSolverService _solverService = new();
    private List<SimplexTableauState> _allStates = [];
    private DispatcherTimer? _playbackTimer;

    [ObservableProperty] private int _numVariables = 2;
    [ObservableProperty] private int _numConstraints = 3;
    [ObservableProperty] private string _errorMessage = string.Empty;
    [ObservableProperty] private bool _isGridGenerated;
    
    [ObservableProperty] private SimplexTableauState? _currentState;
    [ObservableProperty] private int _currentStepIndex;
    [ObservableProperty] private int _totalSteps;
    [ObservableProperty] private bool _hasResults;
    [ObservableProperty] private bool _isPlaying;
    [ObservableProperty] private int _playbackDelayMs = 1500;
    
    public string PlayButtonText => IsPlaying ? "⏸ Пауза" : "▶ Анімація кроків";

    [ObservableProperty] private string _mathematicalFormulation = string.Empty;

    public ObservableCollection<DataRowData> MatrixA { get; } = [];
    public ObservableCollection<DataRowData> VectorC { get; } = [];
    public ObservableCollection<DataRowData> VectorB { get; } = [];

    public MainWindowViewModel()
    {
        _playbackTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(PlaybackDelayMs) };
        _playbackTimer.Tick += (s, e) => NextStep();
    }

    partial void OnPlaybackDelayMsChanged(int value)
    {
        if (_playbackTimer != null)
        {
            _playbackTimer.Interval = TimeSpan.FromMilliseconds(value);
        }
    }

    [RelayCommand]
    private void GenerateGrid()
    {
        ErrorMessage = string.Empty;
        HasResults = false;
        CurrentState = null;
        PausePlayback();

        if (NumVariables <= 0 || NumConstraints <= 0)
        {
            ErrorMessage = "Dimensions must be greater than 0.";
            IsGridGenerated = false;
            return;
        }

        MatrixA.Clear();
        VectorC.Clear();
        VectorB.Clear();

        for (int i = 0; i < NumConstraints; i++)
        {
            var rowA = new DataRowData();
            for (int j = 0; j < NumVariables; j++) rowA.Cells.Add(new DataCell { Value = "0" });
            MatrixA.Add(rowA);

            var rowB = new DataRowData();
            rowB.Cells.Add(new DataCell { Value = "0" });
            VectorB.Add(rowB);
        }

        var rowC = new DataRowData();
        for (int j = 0; j < NumVariables; j++) rowC.Cells.Add(new DataCell { Value = "0" });
        VectorC.Add(rowC);

        IsGridGenerated = true;
    }

    [RelayCommand]
    private void Calculate()
    {
        ErrorMessage = string.Empty;
        PausePlayback();

        if (!IsGridGenerated) return;

        try
        {
            double[,] A = new double[NumConstraints, NumVariables];
            double[] b = new double[NumConstraints];
            double[] c = new double[NumVariables];

            for (int i = 0; i < NumConstraints; i++)
            {
                b[i] = Convert.ToDouble(VectorB[i].Cells[0].Value);
                for (int j = 0; j < NumVariables; j++) A[i, j] = Convert.ToDouble(MatrixA[i].Cells[j].Value);
            }

            for (int j = 0; j < NumVariables; j++)
                c[j] = Convert.ToDouble(VectorC[0].Cells[j].Value);

            MathematicalFormulation = MathFormulationBuilder.GenerateModelString(c, A, b);

            _allStates = _solverService.Solve(c, A, b).ToList();
            TotalSteps = _allStates.Count;
            
            HasResults = true;
            GoToStep(0);
        }
        catch (FormatException)
        {
            ErrorMessage = "Введені дані мають бути коректними числами.";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Помилка: {ex.Message}";
        }
    }

    [RelayCommand(CanExecute = nameof(CanGoPrevious))]
    private void PreviousStep()
    {
        PausePlayback();
        if (CurrentStepIndex > 0) GoToStep(CurrentStepIndex - 1);
    }
    private bool CanGoPrevious() => HasResults && CurrentStepIndex > 0;

    [RelayCommand(CanExecute = nameof(CanGoNext))]
    private void NextStep()
    {
        if (CurrentStepIndex < TotalSteps - 1) GoToStep(CurrentStepIndex + 1);
        else PausePlayback();
    }
    private bool CanGoNext() => HasResults && CurrentStepIndex < TotalSteps - 1;

    [RelayCommand]
    private void SolveAll()
    {
        PausePlayback();
        if (HasResults) GoToStep(TotalSteps - 1);
    }

    [RelayCommand]
    private void Restart()
    {
        PausePlayback();
        if (HasResults) GoToStep(0);
    }

    [RelayCommand]
    private void TogglePlayback()
    {
        if (IsPlaying) PausePlayback();
        else StartPlayback();
    }

    [RelayCommand]
    private void Stop()
    {
        PausePlayback();
        if (HasResults) GoToStep(0);
    }

    private void StartPlayback()
    {
        if (!HasResults || CurrentStepIndex >= TotalSteps - 1) 
            GoToStep(0);

        IsPlaying = true;
        _playbackTimer?.Start();
    }

    private void PausePlayback()
    {
        IsPlaying = false;
        _playbackTimer?.Stop();
    }

    private void GoToStep(int index)
    {
        CurrentStepIndex = index;
        CurrentState = _allStates[index];
        PreviousStepCommand.NotifyCanExecuteChanged();
        NextStepCommand.NotifyCanExecuteChanged();
    }

    partial void OnIsPlayingChanged(bool value)
    {
        OnPropertyChanged(nameof(PlayButtonText));
    }
}
