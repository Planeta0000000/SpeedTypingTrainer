using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SpeedTypingTrainer
{
    public partial class Form1 : Form
    {
        // Таймер для измерения времени
        private Stopwatch stopwatch;
        private Timer timer;
        private string targetText = "Ну что, потренируемся эти ваши буковы писать блин";

        public Form1()
        {
            InitializeComponent();
            InitializeCustomComponents();
        }
        private void InitializeCustomComponents()
        {
            stopwatch = new Stopwatch();
            timer = new Timer();
            timer.Interval = 100; // обновление каждые 100 мс
            timer.Tick += Timer_Tick;

            buttonStart.Click += ButtonStart_Click;
            buttonReset.Click += ButtonReset_Click;
            textBoxInput.TextChanged += TextBoxInput_TextChanged;

            // Отображаем текст-образец
            labelSampleText.Text = targetText;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ButtonStart_Click(object sender, EventArgs e)
        {
            // Подготавливаем поле ввода
            textBoxInput.Clear();
            textBoxInput.Enabled = true;
            textBoxInput.Focus();

            // Сброс результата и таймера
            labelResult.Text = "";
            stopwatch.Reset();
            stopwatch.Start();
            timer.Start();

            // Блокируем кнопку Старт, разблокируем Заново
            buttonStart.Enabled = false;
            buttonReset.Enabled = true;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (stopwatch.IsRunning)
            {
                labelTimer.Text = $"Время: {stopwatch.Elapsed.Seconds}.{stopwatch.Elapsed.Milliseconds / 100} с";
            }
        }

        private void TextBoxInput_TextChanged(object sender, EventArgs e)
        {
            // Если длина введённого текста совпала с образцом, завершаем
            if (textBoxInput.Text.Length == targetText.Length)
            {
                FinishTraining();
            }
        }

        private void FinishTraining()
        {
            stopwatch.Stop();
            timer.Stop();

            // Скорость (символов в минуту)
            double minutes = stopwatch.Elapsed.TotalMinutes;
            int symbolsTyped = textBoxInput.Text.Length;
            int speed = minutes > 0 ? (int)(symbolsTyped / minutes) : symbolsTyped;

            // Подсчёт ошибок (посимвольное сравнение)
            int errors = 0;
            for (int i = 0; i < targetText.Length; i++)
            {
                if (i < textBoxInput.Text.Length && textBoxInput.Text[i] != targetText[i])
                    errors++;
            }
            double accuracy = (double)(targetText.Length - errors) / targetText.Length * 100;

            labelResult.Text = $"Скорость: {speed} зн/мин   Ошибки: {errors}   Точность: {accuracy:F1}%";

            textBoxInput.Enabled = false;
        }

        private void ButtonReset_Click(object sender, EventArgs e)
        {
            stopwatch.Stop();
            timer.Stop();

            textBoxInput.Enabled = false;
            textBoxInput.Clear();
            labelTimer.Text = "Время: 0 с";
            labelResult.Text = "";

            buttonStart.Enabled = true;
            buttonReset.Enabled = false;
        }
    }
}