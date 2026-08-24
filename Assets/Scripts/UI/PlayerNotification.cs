using UnityEngine;
using VContainer;
using TMPro;

public class PlayerNotification : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI notificationText;

    private IPlayerNotificationService _promptService;

    [Inject]
    private void Construct(IPlayerNotificationService promptService)
    {
        _promptService = promptService;
        _promptService.TextChanged += SetText;
        SetText(_promptService.Text);
    }

    private void OnDestroy()
    {
        if (_promptService != null) _promptService.TextChanged -= SetText;
    }

    private void SetText(string text)
    {
        notificationText.text = text;
    }
}
