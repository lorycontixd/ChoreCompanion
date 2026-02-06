namespace ChoreCompanion
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new AppShell())
            {
                Title = "Chore Companion",
                Width = 800,
                Height = 600,
                X = 100,
                Y = 100
            };
            
            return window;
        }
    }
}