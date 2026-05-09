using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace PNASystems_MutliTool.Tools;

public partial class LoremIpsumTool : UserControl
{
    private static readonly string[] Words =
    [
        "lorem", "ipsum", "dolor", "sit", "amet", "consectetur", "adipiscing",
        "elit", "sed", "do", "eiusmod", "tempor", "incididunt", "ut", "labore",
        "et", "dolore", "magna", "aliqua", "ut", "enim", "ad", "minim", "veniam",
        "quis", "nostrud", "exercitation", "ullamco", "laboris", "nisi", "ut",
        "aliquip", "ex", "ea", "commodo", "consequat", "duis", "aute", "irure",
        "dolor", "in", "reprehenderit", "in", "voluptate", "velit", "esse",
        "cillum", "dolore", "eu", "fugiat", "nulla", "pariatur", "excepteur",
        "sint", "occaecat", "cupidatat", "non", "proident", "sunt", "in", "culpa",
        "qui", "officia", "deserunt", "mollit", "anim", "id", "est", "laborum"
    ];

    public LoremIpsumTool()
    {
        InitializeComponent();
    }

    private void GenerateButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (!int.TryParse(CountTextBox.Text, out var paragraphs) || paragraphs < 1 || paragraphs > 100)
            {
                OutputTextBox.Text = "Paragraphs must be between 1 and 100.";
                return;
            }

            if (!int.TryParse(WordsTextBox.Text, out var wordsPerPara) || wordsPerPara < 5 || wordsPerPara > 500)
            {
                OutputTextBox.Text = "Words per paragraph must be between 5 and 500.";
                return;
            }

            var sb = new StringBuilder();
            var rng = new Random();

            for (int p = 0; p < paragraphs; p++)
            {
                var paraWords = new List<string>();
                for (int w = 0; w < wordsPerPara; w++)
                {
                    paraWords.Add(Words[rng.Next(Words.Length)]);
                }

                var sentence = string.Join(" ", paraWords);
                sentence = char.ToUpperInvariant(sentence[0]) + sentence.Substring(1) + ".";
                sb.AppendLine(sentence);
                sb.AppendLine();
            }

            OutputTextBox.Text = sb.ToString().TrimEnd();
        }
        catch (Exception ex)
        {
            OutputTextBox.Text = $"Error: {ex.Message}";
        }
    }

    private async void CopyButton_Click(object sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrEmpty(OutputTextBox.Text))
        {
            try
            {
                Clipboard.SetText(OutputTextBox.Text);
            }
            catch
            {
                await Task.Delay(100);
                try { Clipboard.SetText(OutputTextBox.Text); } catch { }
            }
        }
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        OutputTextBox.Clear();
    }
}
