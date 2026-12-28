using System;
using TMPro;
using UnityEngine;

/// <summary>
/// Legacy component: keeps the button's label in sync with the current microphone state.
/// NOTE: Its functionality has been merged into MicrophoneToggleButton.
/// Kept for backwards-compatibility with existing scenes.
/// </summary>
[Obsolete("Use MicrophoneToggleButton which handles both icon and label.")]
public class MicToggleButtonUI : MonoBehaviour
{
    [SerializeField] private MonoBehaviour dictationController;
    [SerializeField] private TMP_Text label;

    private ISpeechService _speechService;

    private void Reset()
    {
        label = GetComponentInChildren<TMP_Text>();
        ResolveSpeechService();
    }

    private void Awake()
    {
        if (label == null)
        {
            label = GetComponentInChildren<TMP_Text>();
        }

        ResolveSpeechService();
    }

    private void ResolveSpeechService()
    {
        if (dictationController is ISpeechService service)
        {
            _speechService = service;
        }
        else
        {
            foreach (var mb in FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
            {
                if (mb is ISpeechService s)
                {
                    _speechService = s;
                    dictationController = mb;
                    break;
                }
            }
        }
    }

    private void OnEnable()
    {
        ResolveSpeechService();
        if (_speechService != null)
        {
            _speechService.OnMicrophoneStateChanged += UpdateLabel;
            UpdateLabel(_speechService.IsMicrophoneEnabled);
        }
    }

    private void OnDisable()
    {
        if (_speechService != null)
        {
            _speechService.OnMicrophoneStateChanged -= UpdateLabel;
        }
    }

    private void UpdateLabel(bool microphoneEnabled)
    {
        if (label != null)
        {
            label.text = microphoneEnabled ? "Microfon: Pornit" : "Microfon: Oprit";
        }
    }
}
