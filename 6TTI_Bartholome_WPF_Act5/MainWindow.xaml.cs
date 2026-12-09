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

namespace _6TTI_Bartholome_WPF_Act5
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        TextBlock premierAnimal = null;
        int pairesTrouvees = 0;
        bool comparaisonEnCours = false; //Empêche de sélectionner un troisième animal pendant la comparaison.
        public MainWindow()
        {
            InitializeComponent();
            PreparerInterface();
            Interface();
            Animaux();            
        }
        public void PreparerInterface()
        {
            ColumnDefinition[] colDef = new ColumnDefinition[16];
            RowDefinition[] rowDef = new RowDefinition[16];
            for (int i = 0; i < 4; i++)
            {
                colDef[i] = new ColumnDefinition();
                MainGrid.ColumnDefinitions.Add(colDef[i]);
                rowDef[i] = new RowDefinition();
                MainGrid.RowDefinitions.Add(rowDef[i]);
            }
        }
        public void Interface()
        {
            for (int iLigne = 0; iLigne < 4; iLigne++)
            {
                for (int iColonne = 0; iColonne < 4; iColonne++)
                {
                    TextBlock textBlock = new TextBlock();
                    textBlock.Text = " ? ";
                    Grid.SetColumn(textBlock, iLigne);
                    Grid.SetRow(textBlock, iColonne);
                    textBlock.HorizontalAlignment = HorizontalAlignment.Center;
                    textBlock.VerticalAlignment = VerticalAlignment.Center;
                    textBlock.FontSize = 25;
                    textBlock.FontWeight = FontWeights.Bold;
                    textBlock.MouseLeftButtonDown += Event_Click;
                    MainGrid.Background = Brushes.LightGreen;
                    MainGrid.Children.Add(textBlock);
                }
            }
        }
        //async	permet d'utiliser une méthode asynchrone.
        //textBlock.Text != " ? " empêche de sélectionner un animal déjà affiché.
        public async void Event_Click(object sender, MouseButtonEventArgs e)
        {
            TextBlock textBlock = (TextBlock)sender;

            if (comparaisonEnCours || textBlock.Text != " ? ")
            {
                return;
            }

            textBlock.Text = textBlock.Tag.ToString();

            if (premierAnimal == null)
            {
                premierAnimal = textBlock;
            }
            else if (premierAnimal != textBlock)
            {
                comparaisonEnCours = true;

                await ComparerAnimaux(premierAnimal, textBlock);

                premierAnimal = null;
                comparaisonEnCours = false;
            }
        }
        public void Animaux()
        {
            List<string> animalEmoji = new List<string>()
            {
                "🐈","🐈","🐵","🐵","🐷","🐷","🐱","🐱","🐐","🐐","🐯","🐯","🦊","🦊","🐼","🐼"
            };
            Random random = new Random();
            foreach (TextBlock textBlock in MainGrid.Children.OfType<TextBlock>())
            {
                int index = random.Next(animalEmoji.Count);
                textBlock.Tag = animalEmoji[index];
                textBlock.Text = " ? ";
                animalEmoji.RemoveAt(index);
            }
        }
        //await Task.Delay(1000) attend une seconde sans bloquer l'interface graphique.
        public async Task ComparerAnimaux(TextBlock animal1, TextBlock animal2)
        {
            if (animal1.Tag.ToString() == animal2.Tag.ToString())
            {
                pairesTrouvees++;

                if (pairesTrouvees == 8)
                {
                    MessageBox.Show("Bravo, tu as trouvé tous les animaux !");
                    Close();
                }
            }
            else
            {
                await Task.Delay(1000);

                animal1.Text = " ? ";
                animal2.Text = " ? ";
            }
        }
    }
}