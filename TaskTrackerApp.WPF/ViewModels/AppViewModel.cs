using System.ComponentModel;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using TaskTrackerApp.Core.Interactions;
using TaskTrackerApp.Core.Data;
using System.Collections.Generic;

namespace TaskTrackerApp.WPF.ViewModels;

public class AppViewModel: INotifyPropertyChanged
{
    public ObservableCollection<Task> Tasks { get; set; }

    public AppViewModel()
    {
        TrackerInteractions.Tracker.GetTasks();
        Tasks = new ObservableCollection<Task>();
    }
    
    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}