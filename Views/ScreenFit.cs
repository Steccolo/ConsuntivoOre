using Avalonia;
using Avalonia.Controls;

namespace ConsuntivoOre.Views;

/// <summary>
/// Tiene le finestre dentro l'area utile dello schermo su cui si aprono.
/// Su un portatile piccolo con la scala di Windows alta (es. 14" al 150%) la finestra principale, alta 960,
/// centrata usciva sopra il bordo: barra del titolo e pulsanti chiudi/riduci/ingrandisci non si vedevano.
/// </summary>
internal static class ScreenFit
{
    /// <summary>Riduce la finestra se non ci sta (anche sotto il minimo, se serve) e la riporta dentro lo schermo.</summary>
    public static void Apply(Window window)
    {
        if (window.WindowState != WindowState.Normal) return;
        var screen = window.Screens.ScreenFromWindow(window) ?? window.Screens.Primary;
        if (screen is null) return;

        PixelRect area = screen.WorkingArea;
        double scale = screen.Scaling > 0 ? screen.Scaling : 1;

        // Width/Height sono l'area interna: bordi e barra del titolo vanno aggiunti a parte.
        Size client = window.ClientSize;
        Size frame = window.FrameSize ?? new Size(client.Width, client.Height + 32);
        double extraW = Math.Max(0, frame.Width - client.Width);
        double extraH = Math.Max(0, frame.Height - client.Height);

        double maxW = area.Width / scale - extraW;
        double maxH = area.Height / scale - extraH;
        bool resized = false;
        if (client.Width > maxW && maxW > 0)
        {
            window.MinWidth = Math.Min(window.MinWidth, maxW);
            window.Width = maxW;
            resized = true;
        }
        if (client.Height > maxH && maxH > 0)
        {
            window.MinHeight = Math.Min(window.MinHeight, maxH);
            window.Height = maxH;
            resized = true;
        }

        int frameW = (int)Math.Ceiling((Math.Min(client.Width, maxW) + extraW) * scale);
        int frameH = (int)Math.Ceiling((Math.Min(client.Height, maxH) + extraH) * scale);
        PixelPoint pos = window.Position;
        int x, y;
        if (resized)
        {
            // Ridotta: la si ricentra nello spazio disponibile.
            x = area.X + Math.Max(0, (area.Width - frameW) / 2);
            y = area.Y + Math.Max(0, (area.Height - frameH) / 2);
        }
        else
        {
            x = Math.Clamp(pos.X, area.X, Math.Max(area.X, area.Right - frameW));
            y = Math.Clamp(pos.Y, area.Y, Math.Max(area.Y, area.Bottom - frameH));
        }
        if (x != pos.X || y != pos.Y) window.Position = new PixelPoint(x, y);
    }
}
