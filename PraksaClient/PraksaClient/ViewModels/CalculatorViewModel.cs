using PraksaClient.Helpers;
using PraksaClient.Models;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Input;
using System.Windows.Media.Media3D;

namespace PraksaClient.ViewModels
{
    public class CalculatorViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private readonly Calculator _calculator = new Calculator();

        private string displayText = "0";
        private string expression = "";

        private bool isNewEntry = true;

        public string DisplayText
        {
            get => displayText;
            set
            {
                if (displayText != value)
                {
                    displayText = value;
                    OnPropertyChanged(nameof(DisplayText));
                }
            }
        }

        #region Commands
        public RelayCommand<string> NumberCommand { get; }
        public RelayCommand<string> OperatorCommand { get; }
        public RelayCommand<string> EqualsCommand { get; }
        public RelayCommand<string> ClearCommand { get; }
        #endregion

        #region Constructors 
        public CalculatorViewModel()
        {
            NumberCommand = new RelayCommand<string>(OnNumberPressed);
            OperatorCommand = new RelayCommand<string>(OnOperatorPressed);
            EqualsCommand = new RelayCommand<string>(OnEqualsPressed);
            ClearCommand = new RelayCommand<string>(OnClearPressed);
        }
        #endregion

        #region Private methods 
        private void OnNumberPressed(string number)
        {
            if (isNewEntry)
            {
                if (number == ".") 
                {
                    DisplayText = "0.";
                }
                else
                {
                    DisplayText = number;
                }
                isNewEntry = false;
            }
            else
            {
                if (number == "." && DisplayText.Contains("."))
                    return;

                DisplayText += number; 
            }
        }

        private void OnOperatorPressed(string op) 
        {
            expression += DisplayText + op; 
            isNewEntry = true; 
        }

        private void OnEqualsPressed(string obj)
        {
            try
            {
                expression += DisplayText; 

                double result = _calculator.Calculate(expression); 

                DisplayText = FormatResult(result); 

                expression = DisplayText; 
                isNewEntry = true;
            }
            catch
            {
                DisplayText = "Error";
                expression = "";
                isNewEntry = true;
            }
        }

        private void OnClearPressed(string obj)
        {
            DisplayText = "0";
            expression = "";
            isNewEntry = true;
        }
        #endregion

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this,
                new PropertyChangedEventArgs(propertyName));
        }

        private static string FormatResult(double value)
        {
            return value == (long)value
                ? ((long)value).ToString()
                : value.ToString("G10"); // "G10" format - razuman broj značajnih cifara, bez nepotrebnih nula na kraju
        }
    }
}
