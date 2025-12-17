using System.Diagnostics;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text.Json;
using System.Windows.Input;
using ToDoMaui.Models;

namespace ToDoMaui.ViewModels
{
    public class TodoViewModel : INotifyPropertyChanged
    {
        private string _newTodoTitle = string.Empty;
        private readonly string _filePath;
        public ObservableCollection<Todo> Todos { get; set; }

        public string NewTodoTitle
        {
            get { return _newTodoTitle; }
            set
            {
                if (_newTodoTitle != value)
                {
                    _newTodoTitle = value;
                    OnPropertyChanged(nameof(NewTodoTitle));
                    ((Command)AddTodoCommand).ChangeCanExecute();
                }
            }
        }

        public ICommand AddTodoCommand { get; }
        public ICommand DeleteTodoCommand { get; }
        public ICommand ToggleCompletedCommand { get; }

        public TodoViewModel()
        {
            _filePath = Path.Combine(FileSystem.AppDataDirectory, "todos.json");
            Todos = new ObservableCollection<Todo>();

            AddTodoCommand = new Command(AddTodo, CanAddTodo);
            DeleteTodoCommand = new Command<Todo>(DeleteTodo);
            ToggleCompletedCommand = new Command<Todo>(ToggleCompleted);

            LoadTodos();
        }

        private bool CanAddTodo()
        {
            return !string.IsNullOrWhiteSpace(NewTodoTitle);
        }

        private void AddTodo()
        {
            if (!string.IsNullOrWhiteSpace(NewTodoTitle))
            {
                var todo = new Todo
                {
                    Id = Guid.NewGuid(),
                    Title = NewTodoTitle.Trim(),
                    IsCompleted = false
                };

                Todos.Add(todo);
                NewTodoTitle = string.Empty;

                SaveTodosAsync();
            }
        }

        private void DeleteTodo(Todo? todo)
        {
            if (todo != null)
            {
                Todos.Remove(todo);
                SaveTodosAsync();
            }
        }

        private void ToggleCompleted(Todo? todo)
        {
            if (todo != null)
            {
                todo.IsCompleted = !todo.IsCompleted;
                SaveTodosAsync();
            }
        }

        private async Task SaveTodosAsync()
        {
            try
            {
                var json = JsonSerializer.Serialize(Todos.ToList());
                await File.WriteAllTextAsync(_filePath, json);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ошибка сохранения: {ex.Message}");
            }
        }

        private async void LoadTodos()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    var json = await File.ReadAllTextAsync(_filePath);
                    var todos = JsonSerializer.Deserialize<List<Todo>>(json);

                    if (todos != null)
                    {
                        foreach (var todo in todos)
                        {
                            Todos.Add(todo);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ошибка загрузки: {ex.Message}");
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}