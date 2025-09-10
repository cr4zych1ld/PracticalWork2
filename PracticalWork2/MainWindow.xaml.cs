using System;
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

namespace PracticalWork2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        double[,] matr;
        double[,] matrTransporate;

        private void btnCreateMatr_Click(object sender, RoutedEventArgs e)
        {
            if (Int32.TryParse(tbRazmerMatr.Text, out int razmer))
            {
                Random rnd = new Random();
                matr = new double[razmer, razmer];
                for (int i = 0; i < razmer; i++)
                    for (int j = 0; j < razmer; j++)
                        matr[i, j] = rnd.Next(10);
                dataGridIshodnaiMatr.ItemsSource = VisualArray.ToDataTable(matr).DefaultView;
            }
        }

        private void btnTransporatedMatr_Click(object sender, RoutedEventArgs e)
        {
            if (matr != null)
            {
                int rows = matr.GetLength(0);
                int cols = matr.GetLength(1);
                matrTransporate = new double[cols, rows];

                for (int i = 0; i < rows; i++)
                    for (int j = 0; j < cols; j++)
                        matrTransporate[j, i] = matr[i, j];
                dataGridTransporateMatr.ItemsSource = VisualArray.ToDataTable(matrTransporate).DefaultView;
            }
            else MessageBox.Show("Сначала создайте матрицу", "Ошибка:");
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            tbRazmerMatr.Clear();
            matr = null;
            dataGridIshodnaiMatr.ItemsSource = null;
            matrTransporate = null;
            dataGridTransporateMatr.ItemsSource = null;
        }
    }
}