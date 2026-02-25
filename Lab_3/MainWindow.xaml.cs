using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Lab_3.Figures;
using Lab_3.Creators;

namespace Lab_3
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ColorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ColorComboBox.SelectedItem is not ComboBoxItem selectedItem)
                return;

            FiguresPanel.Children.Clear();

            CircleCreator circleCreator = null;
            SquareCreator squareCreator = null;
            TriangleCreator triangleCreator = null;

            switch (selectedItem.Content.ToString())
            {
                case "Red":
                    circleCreator = new RedCircleCreator();
                    squareCreator = new RedSquareCreator();
                    triangleCreator = new RedTriangleCreator();
                    break;
                case "Green":
                    circleCreator = new GreenCircleCreator();
                    squareCreator = new GreenSquareCreator();
                    triangleCreator = new GreenTriangleCreator();
                    break;
                case "Blue":
                    circleCreator = new BlueCircleCreator();
                    squareCreator = new BlueSquareCreator();
                    triangleCreator = new BlueTriangleCreator();
                    break;

                default:
                    return;
            }

            FiguresPanel.Children.Add(circleCreator.CreateCircle().CreateUIElement());
            FiguresPanel.Children.Add(squareCreator.CreateSquare().CreateUIElement());
            FiguresPanel.Children.Add(triangleCreator.CreateTriangle().CreateUIElement());
        }
    }
}