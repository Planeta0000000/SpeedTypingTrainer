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
        private int maxSeconds = 60; // Максимальное время в секундах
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
            labelResult.ForeColor = Color.Black; // <-- добавить сброс цвета
            labelTimer.ForeColor = Color.Black;  // <-- добавить сброс цвета

            stopwatch.Reset();
            stopwatch.Start();
            timer.Start();

            isGameOver = false; 

            // Блокируем кнопку Старт, разблокируем Заново
            buttonStart.Enabled = false;
            buttonReset.Enabled = true;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (stopwatch.IsRunning && !isGameOver)
            {
                double elapsedSeconds = stopwatch.Elapsed.TotalSeconds;

                // Форматируем время: минуты:секунды
                int minutes = (int)elapsedSeconds / 60;
                int seconds = (int)elapsedSeconds % 60;
                int milliseconds = (int)((elapsedSeconds - (int)elapsedSeconds) * 100);

                labelTimer.Text = $"Время: {minutes:00}:{seconds:00}.{milliseconds:00}";

                // Проверка на превышение лимита времени
                if (elapsedSeconds >= maxSeconds)
                {
                    TimeOut();
                }

                // Визуальное предупреждение, если осталось мало времени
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
        }

        private void TextBoxInput_TextChanged(object sender, EventArgs e)
        {
            if (isGameOver) return;
            // Обновляем информацию о прогрессе
            UpdateRemainingChars();

            // Если длина введённого текста совпала с образцом, завершаем
            if (textBoxInput.Text.Length == targetText.Length)
            {
                FinishTraining();
            }
        }

        private void UpdateRemainingChars()
        {
            // Показываем прогресс в заголовке формы или в отдельном лейбле
            int typed = textBoxInput.Text.Length;
            int total = targetText.Length;
            int remaining = total - typed;

            // Можно добавить отдельный Label для прогресса или использовать существующий
            // Например, добавим текст в labelTimer (но лучше создать отдельный label)
            // Для простоты будем обновлять Text существующего labelResult
            // Но чтобы не затирать финальный результат, будем показывать только во время набора
            if (!isGameOver && stopwatch.IsRunning)
            {
                // Можно показывать прогресс где-то ещё, например в заголовке формы
                this.Text = $"Осталось символов: {remaining}";
            }
        }

        private void FinishTraining()
        {
            stopwatch.Stop();
            timer.Stop();
            isGameOver = true;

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

            // Определяем цвет результата в зависимости от точности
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

            // Возвращаем заголовок формы
            this.Text = "Тренажёр скорости печати";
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
            buttonReset.Enabled = false;

            this.Text = "Тренажёр скорости печати";
            UpdateRemainingChars();
        }
    }
}