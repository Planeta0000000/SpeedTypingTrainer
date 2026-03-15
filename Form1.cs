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
        private Stopwatch stopwatch;
        private Timer timer;
        private string targetText;
        private int maxSeconds;
        private bool isGameOver = false;

        public Form1()
        {
            InitializeComponent();
            InitializeCustomComponents();
        }

        private void InitializeCustomComponents()
        {
            stopwatch = new Stopwatch();
            timer = new Timer();
            timer.Interval = 100;
            timer.Tick += Timer_Tick;

            buttonStart.Click += ButtonStart_Click;
            buttonReset.Click += ButtonReset_Click;
            textBoxInput.TextChanged += TextBoxInput_TextChanged;
            comboBoxLevel.SelectedIndexChanged += ComboBoxLevel_SelectedIndexChanged;

            // Устанавливаем выбранный уровень по умолчанию
            comboBoxLevel.SelectedIndex = 0; // 0 = Лёгкий

            UpdateCharCounter();

            UpdateTargetText();
            labelSampleText.Text = targetText;
        }

        private string GetTextForLevel(string level)
        {
            switch (level)
            {
                case "Лёгкий":
                    return "вадим есть матерый булыжник";
                case "Средний":
                    return "Вадим не знал ни о женщинах, ни о клетках";
                case "Сложный":
                    return "К сожалению, молодой господин Евгенфрик не мог прийти на помощь своему другу - клубника в руках была непреодолимым препятствием";
                default:
                    return "Вадим есть матёрый булыжник";
            }
        }

        private int GetMaxSecondsForLevel(string level)
        {
            switch (level)
            {
                case "Лёгкий":
                    return 15;
                case "Средний":
                    return 20;
                case "Сложный":
                    return 30;
                default:
                    return 15;
            }
        }

        private void UpdateTargetText()
        {
            if (comboBoxLevel.SelectedItem != null)
            {
                string selectedLevel = comboBoxLevel.SelectedItem.ToString();
                targetText = GetTextForLevel(selectedLevel);
                labelSampleText.Text = targetText;

                maxSeconds = GetMaxSecondsForLevel(selectedLevel);

                UpdateCharCounter();
            }
        }

        // Новый метод для обновления счётчика символов
        private void UpdateCharCounter()
        {
            if (labelCharCounter == null) return;

            if (string.IsNullOrEmpty(targetText))
            {
                labelCharCounter.Text = "Всего символов: 0";
                return;
            }

            int typed = textBoxInput.Text.Length;
            int total = targetText.Length;
            int remaining = total - typed;

            labelCharCounter.Text = $"Символов: {typed}/{total} (осталось: {remaining})";

            if (remaining == 0)
            {
                labelCharCounter.ForeColor = Color.Green;
            }
            else if (remaining <= 5)
            {
                labelCharCounter.ForeColor = Color.Orange;
            }
            else if (remaining <= 10)
            {
                labelCharCounter.ForeColor = Color.Blue;
            }
            else
            {
                labelCharCounter.ForeColor = Color.Black;
            }
        }
        private void ComboBoxLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateTargetText();
        }

        private void ButtonStart_Click(object sender, EventArgs e)
        {
            UpdateTargetText();

            textBoxInput.Clear();
            textBoxInput.Enabled = true;
            textBoxInput.Focus();
            textBoxInput.BackColor = Color.White;

            labelResult.Text = "";
            labelResult.ForeColor = Color.Black;
            labelTimer.ForeColor = Color.Black;

            stopwatch.Reset();
            stopwatch.Start();
            timer.Start();

            isGameOver = false;

            buttonStart.Enabled = false;
            comboBoxLevel.Enabled = false;
            buttonReset.Enabled = true;

            UpdateCharCounter();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (stopwatch.IsRunning && !isGameOver)
            {
                double elapsedSeconds = stopwatch.Elapsed.TotalSeconds;

                int minutes = (int)elapsedSeconds / 60;
                int seconds = (int)elapsedSeconds % 60;
                int milliseconds = (int)((elapsedSeconds - (int)elapsedSeconds) * 100);

                labelTimer.Text = $"Время: {minutes:00}:{seconds:00}.{milliseconds:00}";

                if (elapsedSeconds >= maxSeconds)
                {
                    TimeOut();
                }

                if (elapsedSeconds > maxSeconds - 10)
                {
                    labelTimer.ForeColor = Color.Red;
                }
                else
                {
                    labelTimer.ForeColor = Color.Black;
                }
            }
        }

        private void TimeOut()
        {
            stopwatch.Stop();
            timer.Stop();
            isGameOver = true;

            textBoxInput.Enabled = false;
            textBoxInput.BackColor = Color.LightCoral;

            int typed = textBoxInput.Text.Length;
            int total = targetText.Length;
            int remaining = total - typed;

            labelResult.Text = $"ВРЕМЯ ВЫШЛО! Осталось напечатать {remaining} символов.";
            labelResult.ForeColor = Color.Red;

            buttonReset.Enabled = true;
            UpdateCharCounter();
        }

        private void TextBoxInput_TextChanged(object sender, EventArgs e)
        {
            if (isGameOver) return;

            UpdateRemainingChars();
            UpdateCharCounter(); // Обновляем счётчик при каждом изменении текста

            if (textBoxInput.Text.Length == targetText.Length)
            {
                FinishTraining();
            }
        }

        private void UpdateRemainingChars()
        {
            int typed = textBoxInput.Text.Length;
            int total = targetText.Length;
            int remaining = total - typed;

            if (!isGameOver && stopwatch.IsRunning)
            {
                this.Text = $"Осталось символов: {remaining}";
            }
        }

        private void FinishTraining()
        {
            stopwatch.Stop();
            timer.Stop();
            isGameOver = true;

            double minutes = stopwatch.Elapsed.TotalMinutes;
            int symbolsTyped = textBoxInput.Text.Length;
            int speed = minutes > 0 ? (int)(symbolsTyped / minutes) : symbolsTyped;

            int errors = 0;
            for (int i = 0; i < targetText.Length; i++)
            {
                if (i < textBoxInput.Text.Length && textBoxInput.Text[i] != targetText[i])
                    errors++;
            }
            double accuracy = (double)(targetText.Length - errors) / targetText.Length * 100;

            Color resultColor;
            if (accuracy >= 95)
                resultColor = Color.Green;
            else if (accuracy >= 80)
                resultColor = Color.Orange;
            else
                resultColor = Color.Red;
            labelResult.Text = $"Скорость: {speed} зн/мин   Ошибки: {errors}   Точность: {accuracy:F1}%";
            labelResult.ForeColor = resultColor;

            textBoxInput.Enabled = false;
            textBoxInput.BackColor = accuracy >= 95 ? Color.LightGreen : Color.LightGoldenrodYellow;

            this.Text = "Тренажёр скорости печати";
            UpdateCharCounter();
        }

        private void ButtonReset_Click(object sender, EventArgs e)
        {
            stopwatch.Stop();
            timer.Stop();
            isGameOver = true;

            textBoxInput.Enabled = false;
            textBoxInput.Clear();
            textBoxInput.BackColor = Color.White;
            labelTimer.Text = "Время: 00:00.00";
            labelTimer.ForeColor = Color.Black;
            labelResult.Text = "";
            labelResult.ForeColor = Color.Black;

            buttonStart.Enabled = true;
            comboBoxLevel.Enabled = true;
            buttonReset.Enabled = false;

            this.Text = "Тренажёр скорости печати";
            UpdateCharCounter();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}