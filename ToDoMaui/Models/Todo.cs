using System.ComponentModel;

namespace ToDoMaui.Models
{
    public class Todo : INotifyPropertyChanged
    {
        private bool _isCompleted;
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;

        public bool IsCompleted
        {
            get { return _isCompleted; } 
            set
            {
                if (_isCompleted != value)
                {
                    _isCompleted = value;
                    OnPropertyChanged(nameof(IsCompleted));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}