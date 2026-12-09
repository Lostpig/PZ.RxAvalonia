namespace PZ.RxAvalonia.Shared.Components;

public interface IListItemComponent<T>
{
    public void UpdateItem(T item);
    public void Collapsed();
}
