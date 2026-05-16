using PraksaClient.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace PraksaClient.Views
{
    /// <summary>
    /// Interaction logic for VideoStoreView.xaml
    /// </summary>
    public partial class VideoStoreView : UserControl
    {
        public VideoStoreView()
        {
            InitializeComponent();
            DataContext = new VideoStoreViewModel();
        }

        private async void MoviesTab_Checked(object sender, RoutedEventArgs e)
        {
            if (MoviesPanel == null) return;
            MoviesPanel.Visibility = Visibility.Visible;
            MembersPanel.Visibility = Visibility.Collapsed;
            RentalsPanel.Visibility = Visibility.Collapsed;

            if(DataContext is VideoStoreViewModel viewModel)
            {
                await viewModel.LoadMoviesTabData();
            }
        }

        private async void MembersTab_Checked(object sender, RoutedEventArgs e)
        {
            if (MembersPanel == null) return;
            MoviesPanel.Visibility = Visibility.Collapsed;
            MembersPanel.Visibility = Visibility.Visible;
            RentalsPanel.Visibility = Visibility.Collapsed;

            if(DataContext is VideoStoreViewModel viewModel)
            {
                await viewModel.LoadMembersTabData();
            }
        }

        private async void RentalsTab_Checked(object sender, RoutedEventArgs e)
        {
            if (RentalsPanel == null) return;

            MoviesPanel.Visibility = Visibility.Collapsed;
            MembersPanel.Visibility = Visibility.Collapsed;
            RentalsPanel.Visibility = Visibility.Visible;

            if (DataContext is VideoStoreViewModel viewModel)
            {
                await viewModel.LoadRentalsTabData();
            }
        }

        private void ShowStatus_Checked(object sender, RoutedEventArgs e)
        {
            if (StatusColumn != null)
                StatusColumn.Visibility = Visibility.Visible;
        }

        private void HideStatus_Checked(object sender, RoutedEventArgs e)
        {
            if (StatusColumn != null)
                StatusColumn.Visibility = Visibility.Collapsed;
        }

    }
}
