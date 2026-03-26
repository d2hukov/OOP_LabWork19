using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace Lab19_Variant5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonCount_Click(object sender, EventArgs e)
        {
            string input = textBoxInput.Text.Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                textBoxResult.Text = "Введіть рядок.";
                return;
            }

            string[] words = input.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            Dictionary<string, int> counts = new Dictionary<string, int>();

            foreach (string word in words)
            {
                string w = word.ToLower();

                if (counts.ContainsKey(w))
                    counts[w]++;
                else
                    counts[w] = 1;
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Однакові слова в рядку:");

            bool found = false;

            foreach (var pair in counts)
            {
                if (pair.Value > 1)
                {
                    sb.AppendLine(pair.Key + " - " + pair.Value);
                    found = true;
                }
            }

            if (!found)
            {
                sb.AppendLine("Однакових слів немає.");
            }

            textBoxResult.Text = sb.ToString();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            string input = textBoxInput.Text.Trim();
            string wordToDelete = textBoxDeleteWord.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(input))
            {
                textBoxResult.Text = "Введіть рядок.";
                return;
            }

            if (string.IsNullOrWhiteSpace(wordToDelete))
            {
                textBoxResult.Text = "Введіть слово для видалення.";
                return;
            }

            string[] words = input.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            List<string> newWords = new List<string>();

            foreach (string word in words)
            {
                if (word.ToLower() != wordToDelete)
                {
                    newWords.Add(word);
                }
            }

            string result = string.Join(" ", newWords);
            textBoxResult.Text = "Рядок після видалення слова:\r\n" + result;
        }
    }
}