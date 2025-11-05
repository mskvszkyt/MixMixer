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
using MixMixer.Helper;

namespace MixMixer
{
    public partial class MainWindow : Window
    {
        private List<string> players = new List<string>();
        private Random rnd = new();
        private Point startPoint; 

        public MainWindow()
        {
            InitializeComponent();
            InitializeDragDrop();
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

        private void ListBox_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            startPoint = e.GetPosition(null);
        }

        private void ListBox_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.StringFormat))
            {
                string? player = e.Data.GetData(DataFormats.StringFormat) as string;
                if (player != null)
                {
                    ListBox sourceList = DragDropHelper.GetSourceListBox();
                    ListBox? targetList = sender as ListBox;

                    if (sourceList != targetList)
                    {
                        sourceList?.Items.Remove(player);
                        targetList?.Items.Add(player);
                    }
                }
            }
        }

        private void ListBox_DragEnter(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(DataFormats.StringFormat) || sender == e.Source)
            {
                e.Effects = DragDropEffects.None;
            }
            else e.Effects = DragDropEffects.Move;
        }

        private void SwitchTeam_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string player)
            {
                if (lbxTeam1.Items.Contains(player))
                {
                    lbxTeam1.Items.Remove(player);
                    lbxTeam2.Items.Add(player);
                }
                else if (lbxTeam2.Items.Contains(player))
                {
                    lbxTeam2.Items.Remove(player);
                    lbxTeam1.Items.Add(player);
                }
            }
        }

        private void InitializeDragDrop()
        {
            ListBox[] listBoxes = { lbxTeam1, lbxTeam2 };
            foreach (ListBox listBox in listBoxes)
            {
                listBox.PreviewMouseMove += (sender, e) =>
                {
                    if (e.LeftButton == MouseButtonState.Pressed)
                    {
                        Point mousePos = e.GetPosition(null);
                        Vector diff = startPoint - mousePos;

                        if (Math.Abs(diff.X) > SystemParameters.MinimumHorizontalDragDistance ||
                            Math.Abs(diff.Y) > SystemParameters.MinimumVerticalDragDistance)
                        {
                            ListBox? lbox = sender as ListBox;
                            string? item = lbox?.SelectedItem as string;

                            if (item != null && lbox != null)
                            {
                                DragDropHelper.SetSourceListBox(lbox);
                                DragDrop.DoDragDrop(lbox, item, DragDropEffects.Move);
                            }
                        }
                    }
                };
            }
        }
    }
}