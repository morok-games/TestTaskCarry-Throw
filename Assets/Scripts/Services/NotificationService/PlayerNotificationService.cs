using System;

public class PlayerNotificationService : IPlayerNotificationService
{
    public string Text { get; private set; }

    public event Action<string> TextChanged;

    public void SetText(string text)
    {
        if (Text == text) return;

        Text = text;
        TextChanged?.Invoke(text);
    }
}
