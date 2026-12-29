using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TaskTrackerApp.Core.Data;

namespace TaskTrackerApp.WPF.Models;

public class Task : INotifyPropertyChanged
{
    public uint Id { get; private set;  }

    public string Description
    {
        get;
        set
        {
            field = value;
            OnPropertyChanged(nameof(Description));
        }
    } = string.Empty;

    public TaskStatus Status
    {
        get;
        set
        {
            field = value;
            OnPropertyChanged(nameof(Status));
        }
    }

    public DateTime CreatedAt
    {
        get;
        set
        {
            field = value;
            OnPropertyChanged(nameof(CreatedAt));
        }
    }

    public DateTime UpdatedAt
    {
        get;
        private set
        {
            field = value;
            OnPropertyChanged(nameof(UpdatedAt));
        }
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
