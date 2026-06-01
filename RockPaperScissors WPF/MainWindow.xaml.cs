using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace RockPaperScissors_WPF
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        static int win_count = 0;
        static int lose_count = 0;
        static int draft_count = 0;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btn_Step_Click(object sender, RoutedEventArgs e)
        {
            Random rand = new Random();
            tb_Step.Text = ">|";
            tb_start.Text = "Чтобы сделать ход нажмите на '>|'";
            int PC_step = rand.Next(1,3+1);
            switch (PC_step)
            {
                case 1:
                    tb_2ndPlayer.Text = "R";
                    break;
                case 2:
                    tb_2ndPlayer.Text = "P";
                    break;
                case 3:
                    tb_2ndPlayer.Text = "S";
                    break;
            }
            if ((tb_1stPlayer.Text == "R" && tb_2ndPlayer.Text == "S") || (tb_1stPlayer.Text == "P" && tb_2ndPlayer.Text == "R") || (tb_1stPlayer.Text == "S" && tb_2ndPlayer.Text == "P"))
            {
                tb_ans.Text = "Player win";
                win_count++;
                tb_wins.Text = $"Win: {win_count}";
            }
            else if (tb_1stPlayer.Text == tb_2ndPlayer.Text)
            {
                tb_ans.Text = "Draft";
                draft_count++;
                tb_drafts.Text = $"Draft: {draft_count}";
            }
            else
            {
                tb_ans.Text = "PC win";
                lose_count++;
                tb_loses.Text = $"Lose: {lose_count}";
            }
        }

        private void Rock_Click(object sender, RoutedEventArgs e)
        {
            tb_1stPlayer.Text = tb_Rock.Text;
        }

        private void Paper_Click(object sender, RoutedEventArgs e)
        {
            tb_1stPlayer.Text = tb_Paper.Text;
        }

        private void Scissors_Click(object sender, RoutedEventArgs e)
        {
            tb_1stPlayer.Text = tb_Scissors.Text;
        }
    }
}
