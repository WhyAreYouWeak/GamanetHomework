using GamanetHomework.Model;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace GamanetHomework.UI.Windows
{
    public partial class MainWindow : System.Windows.Window
    {
        private readonly _AppContext _appContext;
        private readonly MainWindowViewModel _model;

        public MainWindow()
        {
            InitializeComponent();

            _appContext = new _AppContext();
            _model = new MainWindowViewModel(_appContext);

            RootContainer.DataContext = _model;

            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await _model.LoadPersons();
            CbSort.SelectedIndex = 0;
        }

        private void CbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selected = (CbSort.SelectedItem as ComboBoxItem)?.Tag as string ?? string.Empty;
            _model.ApplySort(selected);
        }

        private void CountryCheckBox_Click(object sender, RoutedEventArgs e)
        {
            _model.OnCountryFilterChanged();
            CbCountry.IsDropDownOpen = true; // keep dropdown open after click
        }

        private void PersonsScrollViewer_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (sender is not ScrollViewer scrollViewer) return;

            var grid = FindVisualChild<UniformGrid>(scrollViewer);
            if (grid == null) return;

            var availableWidth = e.NewSize.Width - 16;
            grid.Columns = Math.Max(1, (int)(availableWidth / 360));
        }

        private static T? FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T target) return target;
                var result = FindVisualChild<T>(child);
                if (result != null) return result;
            }
            return null;
        }
    }
}