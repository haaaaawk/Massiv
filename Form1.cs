using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Massiv
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private bool IsSignAlternating(double[] arr)
        {
            if (arr.Length < 2) return false;
            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] == 0 || arr[i - 1] == 0)
                    return false;
                if (arr[i] * arr[i - 1] > 0)
                    return false;
            }
            return true;
        }

        private void buttonProcess_Click(object sender, EventArgs e)
        {
            string input = textBox1.Text;
            if (string.IsNullOrWhiteSpace(input))
            {
                labelEven.Text = "Введите числа";
                labelOdd.Text = "";
                return;
            }
            var parts = input
                .Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
            var numbers = parts
                .Select(s =>
                {
                    int val;
                    return int.TryParse(s, out val) ? (int?)val : null;
                })
                .Where(v => v.HasValue)
                .Select(v => v.Value)
                .ToList();
            if (!numbers.Any())
            {
                labelEven.Text = "Нет чисел";
                labelOdd.Text = "";
                return;
            }
            var even = numbers.Where(n => n % 2 == 0).ToList();
            var odd = numbers.Where(n => n % 2 != 0).ToList();
            labelEven.Text = "Четные: " + (even.Count > 0 ? string.Join(" ", even) : "Нет");
            labelOdd.Text = "Нечетные: " + (odd.Count > 0 ? string.Join(" ", odd) : "Нет");

            listBox1.Items.Clear();
            string[] massiv = textBox1.Text
                .Split(new char[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(line => line.Trim())
                .Where(line => line.Length > 0)
                .ToArray();
            if (massiv.Length == 0)
            {
                MessageBox.Show("Введите массив, каждый в новой строке");
                return;
            }
            bool found = false;
            for (int i = 0; i < massiv.Length; i++)
            {
                try
                {
                    double[] arr = massiv[i]
                        .Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(double.Parse)
                        .ToArray();
                    if (IsSignAlternating(arr))
                    {
                        listBox1.Items.Add($"Массив №{i + 1} - знакочередующийся");
                        found = true;
                    }
                }
                catch
                {
                    listBox1.Items.Add($"Ошибка ввода в массиве №{i + 1}");
                }
            }
            if (!found)
                listBox1.Items.Add("Нет массивов, образующих знакочередующуюся последовательность");
        }
    }
}

