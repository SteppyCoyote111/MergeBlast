using UnityEngine;

// Base for every screen/overlay: a full-screen CanvasGroup that fades in with its children popping in.
public abstract class UiScreen
{
    protected readonly RectTransform Root;
    readonly CanvasGroup _group;

    protected UiScreen(RectTransform parent, string name)
    {
        Root = Ui.Stretch(parent, name);
        _group = Root.gameObject.AddComponent<CanvasGroup>();
        _group.alpha = 0f;
        SetInteractive(false);
        Root.gameObject.SetActive(false);
    }

    public bool IsOpen { get; private set; }

    public void Open(float fade = 0.2f, float pop = 0.35f, float stagger = 0.03f)
    {
        IsOpen = true;
        Root.gameObject.SetActive(true);
        _group.alpha = 0f;
        SetInteractive(true);
        Tween.Fade(_group, 1f, fade);
        int n = 0;
        foreach (Transform c in Root)
        {
            if (c.name == "dim" || c.name == "vignette" || !c.gameObject.activeSelf) continue;
            Tween.PopIn(c, pop, stagger * n++);
        }
    }

    public void Close(float fade = 0.15f)
    {
        if (!IsOpen) return;
        IsOpen = false;
        SetInteractive(false);
        Tween.Fade(_group, 0f, fade, () => { if (!IsOpen) Root.gameObject.SetActive(false); });
    }

    // overlays (pause, skills) use a quicker, non-staggered pop
    public void OpenOverlay() => Open(0.15f, 0.3f, 0f);
    public void CloseOverlay() => Close(0.12f);

    public void BringToFront() => Root.SetAsLastSibling();

    void SetInteractive(bool on) => _group.blocksRaycasts = _group.interactable = on;
}
