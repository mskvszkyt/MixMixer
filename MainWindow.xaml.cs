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

namespace MixMixer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<string> players = new List<string>();
        Random rnd = new();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnMix_Click(object sender, RoutedEventArgs e)
        {
            players.Clear();
            GetPlayers();
            MixTeams();
        }

        private void MixTeams()
        {
            players = players.OrderBy(item => rnd.Next()).ToList();
            LoadTeams();
        }

        private void LoadTeams()
        {
            ClearLbx();
            for (int i = 0; i < players.Count; i++)
            {
                if (i < players.Count/2) lbxTeam1.Items.Add(players[i]);
                else                     lbxTeam2.Items.Add(players[i]);
            }
        }

        private void ClearLbx()
        {
            lbxTeam1.Items.Clear();
            lbxTeam2.Items.Clear();
        }

        private void GetPlayers()
        {
            players = tbxPlayers.Text
                .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .ToList();
        }
    }
}