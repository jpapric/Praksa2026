using PraksaClient.Helpers;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace PraksaClient.ViewModels
{
    public class XMasTreeViewModel : INotifyPropertyChanged
    {
        

        #region private fields
        private string header;
        private string footer;
        private string output;
        private int height;
        private Brush treeColor = Brushes.Green;

        #endregion


        #region public properties
        public string Header
        {
            get { return header; }
            set
            {
                header = value;
                OnPropertyChanged(nameof(Header));
            }
        }

        public string Footer
        {
            get { return footer; }
            set
            {
                footer = value;
                OnPropertyChanged(nameof(Footer));
            }
        }

        public string Output
        {
            get { return output; }
            set
            {
                output = value;
                OnPropertyChanged(nameof(Output));
            }
        }

        public int Height
        {
            get { return height; }
            set
            {
                height = value;
                OnPropertyChanged(nameof(Height));
            }
        }

        public Brush TreeColor
        {
            get { return treeColor; }
            set
            {
                treeColor = value;
                OnPropertyChanged(nameof(TreeColor));
            }
        }
        #endregion

        #region Commands
        public ICommand GenerateCommand { get; }
        public ICommand LightCommand { get; }
        #endregion

        #region Constructor
        public XMasTreeViewModel()
        {
            GenerateCommand = new GenericCommand(Generate, CanGenerate);
            LightCommand = new GenericCommand(Light, CanLight);
        }
        #endregion

        private void Generate()
        {
            Output = $"Generated a Christmas \ntree with header: {Header}, \nfooter: {Footer}, \nand height: {Height}";
            Output = BuildTree(Header, Footer, Height);
            TreeColor = Brushes.Green; 

        }
        private bool CanGenerate()
        {
            return Height > 0;
        }

        #region BuildTree method
        private string BuildTree(string header, string footer, int rowCount)
        {
            string result = "";

            if (!string.IsNullOrWhiteSpace(header))
            {
                result += header + Environment.NewLine + Environment.NewLine;
            }

            int maxWidth = rowCount * 2 - 1;

            for (int row = 1; row <= rowCount; row++)
            {
                string line;

                if (row == 1)
                {
                    line = "*";
                }
                else if (row == rowCount)
                {
                    line = new string('*', maxWidth);
                }
                else
                {
                    int innerSpaces = row * 2 - 3;
                    line = "*" + new string(' ', innerSpaces) + "*";
                }

                int leftSpaces = (maxWidth - line.Length) / 2;
                result += new string(' ', leftSpaces) + line + Environment.NewLine;
            }

            int trunkSpaces = (maxWidth - 1) / 2;
            result += new string(' ', trunkSpaces) + "*" + Environment.NewLine;

            if (!string.IsNullOrWhiteSpace(footer))
            {
                result += Environment.NewLine + footer + Environment.NewLine;
            }

            return result;
        }
        #endregion

        private void Light()
        {
            TreeColor = Brushes.Red; 
        }

        private bool CanLight()
        {
            return true;
        }

        #region interface implementation
        public event NotifyCollectionChangedEventHandler CollectionChanged;
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion
    }
}
