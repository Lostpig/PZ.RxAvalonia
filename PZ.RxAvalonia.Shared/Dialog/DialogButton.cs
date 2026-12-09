using Ursa.Controls;

namespace PZ.RxAvalonia.Shared.Dialog;
public class DialogButton(string text, DialogResult value)
{
    public string Text { get; } = text;
    public bool Validation { get; set; } = false;
    public string[] Styles { get; set; } = [];
    public DialogResult Value { get; } = value;

    public DialogButton SetValidation(bool enable)
    {
        Validation = enable;
        return this;
    }
    public DialogButton SetStyles(params string[] styles)
    {
        Styles = styles;
        return this;
    }

    static public DialogButton Primary(string text, DialogResult value)
    {
        return new DialogButton(text, value) { Styles = ["Primary"] };
    }
    static public DialogButton Danger(string text, DialogResult value)
    {
        return new DialogButton(text, value) { Styles = ["Danger"] };
    }
    static public DialogButton Success(string text, DialogResult value)
    {
        return new DialogButton(text, value) { Styles = ["Success"] };
    }
    static public DialogButton Warning(string text, DialogResult value)
    {
        return new DialogButton(text, value) { Styles = ["Warning"] };
    }
    static public DialogButton Tertiary(string text, DialogResult value)
    {
        return new DialogButton(text, value) { Styles = ["Tertiary"] };
    }
}
