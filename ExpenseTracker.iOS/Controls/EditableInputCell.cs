using CoreAnimation;

namespace ExpenseTracker.iOS.Controls;

/// <summary>
/// Represents a cell which includes as presentation as editing controls.
/// The control animates switching between view/edit modes with animated flipping the label/input.
/// </summary>
[Register("EditableInputCell")]
public class EditableInputCell : UITableViewCell
{
    // not set yet. initial setup will force not animated setup of the controls
    private bool? _isEditing = null;
    private bool _isAnimating = false;

    private const double EditModeSwitchAnimationDelay = 0.1; // in seconds

    public EditableInputCell(nint handle)
        : base(handle) { }

    [Outlet]
    public UITextField Input { get; set; }

    [Outlet]
    public UILabel Info { get; set; }

    /// <summary>
    /// Applies animated changes to the control appearance when switching from view to edit (and vise versa) modes.
    /// Not thread-safe for concurrent calls. Rapid successive calls will be ignored while animation is in progress.
    /// Should only be called from the main UI thread.
    /// </summary>
    /// <param name="isEditing"></param>
    /// <param name="animated"></param>
    public async Task SetIsEditing(bool isEditing, bool animated)
    {
        if (_isEditing == null) // initial setup (in case of initial binding, for instance)
        {
            _isEditing = isEditing;

            Input.Hidden = !isEditing;
            Info.Hidden = isEditing;

            return;
        }

        if (_isAnimating)
            return;

        if (_isEditing != isEditing)
        {
            _isEditing = isEditing;
            _isAnimating = true;

            UIView initial = isEditing ? Info : Input;
            UIView secondary = isEditing ? Input : Info;
            initial.Hidden = false;
            secondary.Hidden = true;
            SetRotation(initial, 0, false);
            SetRotation(secondary, 90, false);

            await SetRotation(initial, 90, true);
            initial.Hidden = true;
            secondary.Hidden = false;
            await Task.Delay(TimeSpan.FromSeconds(EditModeSwitchAnimationDelay));
            await SetRotation(secondary, 0, true);
            _isAnimating = false;
        }
    }

    private Task SetRotation(UIView element, int degrees, bool animated)
    {
        if (!animated)
        {
            SetTransformation(element, degrees);
            return Task.CompletedTask;
        }
        else
        {
            var tcs = new TaskCompletionSource();

            Animate(
                0.3, // duration
                0, // delay
                UIViewAnimationOptions.TransitionNone,
                () =>
                {
                    SetTransformation(element, degrees);
                },
                () =>
                {
                    tcs.SetResult();
                }
            );

            return tcs.Task;
        }
    }

    private void SetTransformation(UIView element, int degrees)
    {
        var tr = CATransform3D.Identity;
        tr.M34 = -1f / 100;
        tr = tr.Rotate(degrees * (float)Math.PI / 180.0f, 1f, 0f, 0f);

        element.Layer.Transform = tr;
    }
}
