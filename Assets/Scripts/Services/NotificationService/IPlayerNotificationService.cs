using System;

public interface IPlayerNotificationService
{
    public string Text { get; }

    public event Action<string> TextChanged;

    public void SetText(string text);
}
