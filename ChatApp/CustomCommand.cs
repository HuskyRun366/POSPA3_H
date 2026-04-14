using System;
using System.Collections.Generic;
using System.Printing;
using System.Text;
using System.Windows.Input;

namespace ChatApp
{
    class CustomCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
        private Func<bool> _canExecute;
        private Action _execute;

        public CustomCommand(Action execute, Func<bool> canExecute = null)
        {
            _canExecute = canExecute;
            _execute = execute;
        }

        public bool CanExecute(object? parameter)
        {
            return _canExecute?.Invoke() ?? true;
        }

        public void Execute(object? parameter)
        {
            _execute();
        }
    }
}
