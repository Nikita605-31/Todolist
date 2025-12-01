using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using todolist.Models;


namespace todolist.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private string _newTaskTitle;

    public string NewTaskTitle
    {
        get => _newTaskTitle;
        set
        {
            if (_newTaskTitle != value)
            {
                _newTaskTitle = value;
                OnPropertyChanged(nameof(NewTaskTitle));
            }
        }
    }

    public ObservableCollection<TaskItem> Items { get; } = new ObservableCollection<TaskItem>();

    public ICommand AddTaskCommand { get; }
    public ICommand DeleteTaskCommand { get; }
    public ICommand ToggleTaskCommand { get; }
    public ICommand ClearAllCommand { get; }
    public MainViewModel()
    {
        AddTaskCommand = new Command<String>(AddTask, (x) => !string.IsNullOrWhiteSpace(x));
        DeleteTaskCommand = new Command<TaskItem>(DeleteTask);
        ToggleTaskCommand = new Command<TaskItem>(ToggleTask);
        ClearAllCommand = new Command(OnClearAll);
    }

    private void AddTask(String title)
    {
        var newTask = new TaskItem { Title = title };
        Items.Add(newTask);
        NewTaskTitle = string.Empty;
    }

    private void DeleteTask(TaskItem task)
    {
        if (task != null)
        {
            Items.Remove(task);
        }
    }

    private void ToggleTask(TaskItem task)
    {
        if (task != null)
        {
            task.IsCompleted = !task.IsCompleted;
        }
    }
    private void OnClearAll()
    {
        Items.Clear();
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}