using System.Windows.Input;

namespace SchiffeVersenkenClient.Util
{
    /// <summary>
    /// Einfacher Command ohne Parameter fuer WPF-Buttons.
    /// </summary>
    internal class RelayCommand : ICommand
    {
        private readonly Action execute;
        private readonly Func<bool>? canExecute;

        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            this.execute = execute;
            this.canExecute = canExecute;
        }

        public bool CanExecute(object? p) => canExecute?.Invoke() ?? true;
        public void Execute(object? p) => execute();
        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
    }

    /// <summary>
    /// Command mit generischem Parameter fuer WPF-Buttons.
    /// </summary>
    internal class RelayCommand<T> : ICommand
    {
        private readonly Action<T> execute;
        private readonly Func<T, bool> canExecute;

        public RelayCommand(Action<T> execute, Func<T, bool> canExecute = null!)
        {
            this.execute = execute;
            this.canExecute = canExecute;
        }

        public bool CanExecute(object? p) => canExecute?.Invoke((T)p!) ?? true;
        public void Execute(object? p) => execute((T)p!);
        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
    }
}
