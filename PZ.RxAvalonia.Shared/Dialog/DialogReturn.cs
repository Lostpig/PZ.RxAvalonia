using Ursa.Controls;

namespace PZ.RxAvalonia.Shared.Dialog;

public record DialogReturn<T>(T Value, DialogResult Result)
{
    public bool IsSure => Result == DialogResult.OK || Result == DialogResult.Yes;
}
