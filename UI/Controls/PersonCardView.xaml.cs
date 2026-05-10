using System.Windows;
using System.Windows.Controls;
using GamanetHomework.Model;

namespace GamanetHomework.UI.Controls
{
    public partial class PersonCardView : UserControl
    {
        public PersonCardView()
        {
            InitializeComponent();
            DataContextChanged += PersonCardView_DataContextChanged;
        }

        // ViewModel created after DataContext (PersonEntity) arrives from parent ItemsControl
        private void PersonCardView_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (e.NewValue is PersonEntity person)
                RootContainer.DataContext = new PersonCardViewModel(person);
        }
    }
}