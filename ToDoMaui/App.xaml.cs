namespace ToDoMaui
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            Window window = new Window(new AppShell());
            window.MinimumWidth = 400;
            window.MinimumHeight = 500;
            window.Width = 500;
            window.Height = 600;
            return window;
        }
    }
}