using System;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(PanelRenderer))]
public class DialogueUI : MonoBehaviour
{
    private Label hint;
    private VisualElement dialogue;
    private Label speaker;
    private Label line;
    private VisualElement options;

    private void Awake()
    {
        GetComponent<PanelRenderer>().RegisterUIReloadCallback(OnUIReload);
    }

    private void OnDestroy()
    {
        GetComponent<PanelRenderer>().UnregisterUIReloadCallback(OnUIReload);
    }

    // Unity calls this as soon as the UXML is loaded
    private void OnUIReload(PanelRenderer panelRenderer, VisualElement root)
    {
        hint = root.Q<Label>("hint");
        dialogue = root.Q<VisualElement>("dialogue");
        speaker = root.Q<Label>("speaker");
        line = root.Q<Label>("line");
        options = root.Q<VisualElement>("options");
    }

    // An empty text hides the hint
    public void SetHint(string text)
    {
        if (hint == null)
        {
            return;
        }
        hint.text = text;
        hint.EnableInClassList("hidden", string.IsNullOrEmpty(text));
    }

    public void Show(string speakerName, string text, params (string label, Action onClick)[] choices)
    {
        speaker.text = speakerName;
        line.text = text;

        options.Clear();
        foreach (var choice in choices)
        {
            var button = new Button(choice.onClick) { text = choice.label };
            button.AddToClassList("option");
            options.Add(button);
        }

        dialogue.RemoveFromClassList("hidden");
    }

    public void Close()
    {
        options.Clear();
        dialogue.AddToClassList("hidden");
    }
}