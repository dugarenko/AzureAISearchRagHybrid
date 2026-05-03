using System.Security.Cryptography;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace DevTools;

public partial class MainWindow : Window
{
    private static readonly SolidColorBrush SuccessBrush = new(Color.FromRgb(22, 163, 74));
    private static readonly SolidColorBrush ErrorBrush   = new(Color.FromRgb(220, 38,  38));
    private static readonly SolidColorBrush InfoBrush    = new(Color.FromRgb(100, 116, 139));

    public MainWindow()
    {
        InitializeComponent();
        PasswordInput.Focus();
    }

    // ── JWT Secret ────────────────────────────────────────────────────────────

    private void GenerateJwt_Click(object sender, RoutedEventArgs e)
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
        var secret = Convert.ToBase64String(bytes);

        JwtSecretBox.Foreground = Brushes.Black;
        JwtSecretBox.Text = secret;
        CopyJwtBtn.IsEnabled = true;

        ShowStatus(JwtStatusText, "✓ Wygenerowano nowy klucz 512-bit (64 bajty, base64)", SuccessBrush);
    }

    private void CopyJwt_Click(object sender, RoutedEventArgs e)
    {
        Clipboard.SetText(JwtSecretBox.Text);
        ShowStatus(JwtStatusText, "✓ Skopiowano do schowka", SuccessBrush);
    }

    // ── BCrypt Hash ───────────────────────────────────────────────────────────

    private void PasswordInput_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
            GenerateHash_Click(sender, e);
    }

    private async void GenerateHash_Click(object sender, RoutedEventArgs e)
    {
        var password = ShowPasswordToggle.IsChecked == true
            ? PasswordVisibleInput.Text
            : PasswordInput.Password;

        if (string.IsNullOrEmpty(password))
        {
            ShowStatus(HashStatusText, "✗ Wpisz hasło przed wygenerowaniem hasha", ErrorBrush);
            return;
        }

        GenerateHashBtn.IsEnabled = false;
        GenerateHashBtn.Content   = "Generowanie...";
        HashResultBox.Foreground  = InfoBrush;
        HashResultBox.Text        = "Trwa haszowanie (BCrypt work factor 12)...";
        CopyHashBtn.IsEnabled     = false;
        HashStatusText.Visibility = Visibility.Collapsed;

        var hash = await Task.Run(() => BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12));

        HashResultBox.Foreground = Brushes.Black;
        HashResultBox.Text       = hash;
        CopyHashBtn.IsEnabled    = true;
        GenerateHashBtn.Content  = "Generuj hash";
        GenerateHashBtn.IsEnabled = true;

        ShowStatus(HashStatusText, "✓ Hash wygenerowany pomyślnie", SuccessBrush);
    }

    private void CopyHash_Click(object sender, RoutedEventArgs e)
    {
        Clipboard.SetText(HashResultBox.Text);
        ShowStatus(HashStatusText, "✓ Skopiowano do schowka", SuccessBrush);
    }

    // ── Pokaż/ukryj hasło ────────────────────────────────────────────────────

    private void ShowPassword_Checked(object sender, RoutedEventArgs e)
    {
        PasswordVisibleInput.Text       = PasswordInput.Password;
        PasswordInput.Visibility        = Visibility.Collapsed;
        PasswordVisibleInput.Visibility = Visibility.Visible;
        PasswordVisibleInput.Focus();
        PasswordVisibleInput.CaretIndex = PasswordVisibleInput.Text.Length;
    }

    private void ShowPassword_Unchecked(object sender, RoutedEventArgs e)
    {
        PasswordInput.Password          = PasswordVisibleInput.Text;
        PasswordVisibleInput.Visibility = Visibility.Collapsed;
        PasswordInput.Visibility        = Visibility.Visible;
        PasswordInput.Focus();
    }

    // ── Helper ────────────────────────────────────────────────────────────────

    private static void ShowStatus(System.Windows.Controls.TextBlock block, string message, SolidColorBrush color)
    {
        block.Text       = message;
        block.Foreground = color;
        block.Visibility = Visibility.Visible;
    }
}
