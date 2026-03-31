using System;
using System.Drawing;
using System.Windows.Forms;

namespace oop6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // Очищення результату перед новим розрахунком
            lblResult.Text = "";
            lblResult.ForeColor = Color.Black;

            try
            {
                // 1. Зчитування годин та хвилин з текстових полів
                int h = int.Parse(txtHours.Text);
                int m = int.Parse(txtMinutes.Text);

                // 2. Валідація: генеруємо помилку, якщо введені від'ємні числа
                if (h < 0 || m < 0)
                {
                    throw new ArgumentException("Час не може бути від'ємним!");
                }

                // 3. Розрахунок (4 варіант: перевід у секунди)
                // 1 година = 3600 сек, 1 хвилина = 60 сек
                int totalSeconds = (h * 3600) + (m * 60);

                // 4. Виведення результату
                lblResult.Text = $"Результат: {totalSeconds} сек.";
            }
            catch (FormatException)
            {
                // Спрацює, якщо в полях не числа або пусто
                lblResult.ForeColor = Color.Red;
                lblResult.Text = "Помилка: Введіть цілі числа!";
            }
            catch (ArgumentException ex)
            {
                // Спрацює для нашого throw (від'ємні значення)
                lblResult.ForeColor = Color.Red;
                lblResult.Text = ex.Message;
            }
            catch (Exception ex)
            {
                // Для будь-яких інших помилок
                MessageBox.Show("Помилка: " + ex.Message);
            }
            finally
            {
                // Блок виконується завжди, як вимагає Лабораторна №20
                Console.WriteLine("Обробка завершена.");
            }
        }

        private void lblResult_Click(object sender, EventArgs e)
        {

        }
    }
}