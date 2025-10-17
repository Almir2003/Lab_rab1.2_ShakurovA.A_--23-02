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

namespace Lab_rab1._2_ShakurovA.A_БПИ_23_02
{
    public partial class MainWindow : Window
    {
        private Function currentFunction;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Arctan_Click(object sender, RoutedEventArgs e)
        {
            currentFunction = new ArctanFunction();
            ShowResult();
        }

        private void Arccot_Click(object sender, RoutedEventArgs e)
        {
            currentFunction = new ArccotFunction();
            ShowResult();
        }

        private void ShowResult()
        {
            if (double.TryParse(InputX.Text, out double x))
            {
                double value = currentFunction.Value(x);
                double derivativeValue = currentFunction.Derivative().Value(x);

                Результат.Text =
                    $"Функция: {currentFunction.Name}\n" +
                    $"Значение f({x}) = {value}\n" +
                    $"Производная f'({x}) = {derivativeValue}";
            }
            else
            {
                Результат.Text = "Ошибка";
            }
        }
    }
}
