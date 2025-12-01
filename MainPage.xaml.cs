namespace todolist
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            BindingContext = new ViewModels.MainViewModel();
        }

        private void OnEntryCompleted(object sender, EventArgs e)
        {
            if (BindingContext is ViewModels.MainViewModel viewModel)
            {
                if (viewModel.AddTaskCommand.CanExecute(null))
                {
                    viewModel.AddTaskCommand.Execute(null);
                }
            }
        }
    }

}
