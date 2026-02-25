using System.Windows;
using System.Windows.Controls;
using Lab_3.Figures;
using Lab_3.Creators;

namespace Lab_3
{
    public partial class MainWindow : Window
    {
        private IFigureFactory currentFactory;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void ColorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ColorComboBox.SelectedItem is not ComboBoxItem selectedItem)
                return;

            FiguresPanel.Children.Clear();

            currentFactory = selectedItem.Content.ToString() switch
            {
                "Red" => new RedFactory(),
                "Green" => new GreenFactory(),
                "Blue" => new BlueFactory(),
                _ => null
            };

            if (currentFactory == null)
                return;

            FiguresPanel.Children.Add(currentFactory.CreateCircle().CreateUIElement());
            FiguresPanel.Children.Add(currentFactory.CreateSquare().CreateUIElement());
            FiguresPanel.Children.Add(currentFactory.CreateTriangle().CreateUIElement());
        }
    }
}