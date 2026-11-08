using System.DirectoryServices.ActiveDirectory;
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

namespace _6TTI_Bartholome_WPF_Act4
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            PreparerInterface();
            Interface();            


        }
        public void PreparerInterface()
        {
            ColumnDefinition[] colDef = new ColumnDefinition[3];
            RowDefinition[] rowDef = new RowDefinition[3];
            for (int i = 0; i < 3; i++)
            {
                colDef[i] = new ColumnDefinition();
                MainGrid.ColumnDefinitions.Add(colDef[i]);
                rowDef[i] = new RowDefinition();
                MainGrid.RowDefinitions.Add(rowDef[i]);
            }
        }
        public void Interface()
        {
            TextBlock txt1 = new TextBlock();
            txt1.Text = "TexteBlock créer dynamiquement";
            Grid.SetRow(txt1, 0);
            Grid.SetColumnSpan(txt1, 3);
            txt1.Background = Brushes.LightBlue;
            txt1.Foreground = Brushes.DarkBlue;
            txt1.FontWeight = FontWeights.Bold;            
            MainGrid.Children.Add(txt1);
            
            for (int ibtn = 0; ibtn < 3; ibtn++)
            {
                Button btn = new Button();
                btn.Content = $"Bouton {ibtn + 1}";
                Grid.SetRow(btn, 1);
                Grid.SetColumn(btn, ibtn);
                btn.Width= 120;
                btn.Height = 120;
                btn.Background = Brushes.LightGreen;
                btn.Foreground = Brushes.DarkGreen;
                MainGrid.Children.Add(btn);
            }
            
            StackPanel panneauInformations = new StackPanel();
            panneauInformations.Orientation = Orientation.Vertical;
            panneauInformations.HorizontalAlignment = HorizontalAlignment.Stretch;
            panneauInformations.VerticalAlignment = VerticalAlignment.Stretch;
            panneauInformations.Background = Brushes.LightYellow;
            Grid.SetRow(panneauInformations, 2);
            Grid.SetColumn(panneauInformations, 0);
            Grid.SetColumnSpan(panneauInformations, 2);
            MainGrid.Children.Add(panneauInformations);

            TextBlock txt2 = new TextBlock();
            txt2.Text = "Infos :";
            txt2.Background = Brushes.Yellow;
            txt2.Foreground = Brushes.Black;
            txt2.HorizontalAlignment = HorizontalAlignment.Stretch;
            txt2.Height = 100;
            panneauInformations.Children.Add(txt2);

            TextBox textBox1 = new TextBox();
            textBox1.HorizontalAlignment = HorizontalAlignment.Stretch;
            textBox1.Height = 30;
            panneauInformations.Children.Add(textBox1);

            ComboBox comboBox = new ComboBox();
            comboBox.Items.Add("Option 1");
            comboBox.Items.Add("Option 2");
            comboBox.SelectedIndex = 0;
            comboBox.Width = 150;
            comboBox.Height = 30;
            comboBox.HorizontalAlignment = HorizontalAlignment.Center;
            comboBox.VerticalAlignment = VerticalAlignment.Center;            
            comboBox.Background = Brushes.LightBlue;
            Grid.SetRow(comboBox, 2);
            Grid.SetColumn(comboBox, 2);
            MainGrid.Children.Add(comboBox);

        }        
    }
}