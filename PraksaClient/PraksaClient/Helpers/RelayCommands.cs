using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace PraksaClient.Helpers
{
    // Source - https://stackoverflow.com/q/13112557
    // Posted by Michael Harper, modified by community. See post 'Timeline' for change history
    // Retrieved 2026-05-07, License - CC BY-SA 3.0

    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T> _execute;  

        public RelayCommand(Action<T> execute) 
        {
            _execute = execute;
        }

        public event EventHandler CanExecuteChanged; 

        public void Execute(object parameter)
        {
            _execute((T)parameter);
        } 
        public bool CanExecute(object parameter){
            return true;
        }
        
    }

}
