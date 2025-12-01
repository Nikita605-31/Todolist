using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace todolist.Models;

public class TaskItem : INotifyPropertyChanged
{
    private string _title;
    private bool _isCompleted;

    public string Title
    {
        get => _title;
        set
        {
            if (_title != value)
            {
                _title = value;
                OnPropertyChanged();
            }
        }
    }

    public bool IsCompleted
    {
        get => _isCompleted;
        set
        {
            if (_isCompleted != value)
            {
                _isCompleted = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CompletionSymbol));
                OnPropertyChanged(nameof(CompletionColor));
                OnPropertyChanged(nameof(TextColor));
                OnPropertyChanged(nameof(TextDecoration));
            }
        }
    }

    public string CompletionSymbol => IsCompleted ? "✅" : "⭕";
    public Color CompletionColor => IsCompleted ? Colors.Green : Colors.Gray;
    public Color TextColor => IsCompleted ? Colors.Gray : Colors.Black;
    public TextDecorations TextDecoration => IsCompleted ? TextDecorations.Strikethrough : TextDecorations.None;

    public event PropertyChangedEventHandler PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}