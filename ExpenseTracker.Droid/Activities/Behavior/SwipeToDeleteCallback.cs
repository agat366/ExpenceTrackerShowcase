using AndroidX.RecyclerView.Widget;

namespace ExpenseTracker.Droid.Activities.Behavior;

/// <summary>
/// Handles left swipe gestures on RecyclerView items to trigger deletion actions
/// </summary>
public class SwipeToDeleteCallback : ItemTouchHelper.Callback
{
    private readonly RecyclerView.Adapter _adapter;
    private readonly Action<int> _onSwiped;

    public SwipeToDeleteCallback(RecyclerView.Adapter adapter, Action<int> onSwiped)
    {
        _adapter = adapter ?? throw new ArgumentNullException(nameof(adapter));
        _onSwiped = onSwiped ?? throw new ArgumentNullException(nameof(onSwiped));
    }

    public override int GetMovementFlags(
        RecyclerView recyclerView,
        RecyclerView.ViewHolder viewHolder
    )
    {
        // Allow swipe left
        int swipeFlags = ItemTouchHelper.Start;
        return MakeMovementFlags(0, swipeFlags);
    }

    public override bool OnMove(
        RecyclerView recyclerView,
        RecyclerView.ViewHolder viewHolder,
        RecyclerView.ViewHolder target
    )
    {
        // No drag & drop
        return false;
    }

    public override void OnSwiped(RecyclerView.ViewHolder viewHolder, int direction)
    {
        // canceling the item disappearing instantly as the user might not go through confirmation of deletion
        _adapter.NotifyItemChanged(viewHolder.AdapterPosition);

        // Notify which item was swiped
        _onSwiped?.Invoke(viewHolder.AdapterPosition);
    }
}
