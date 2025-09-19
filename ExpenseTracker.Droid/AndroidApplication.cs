using Android.Runtime;
using ExpenseTracker.Core;
using JetBrains.Annotations;
using MvvmCross.Platforms.Android.Views;

namespace ExpenseTracker.Droid;

[Preserve(AllMembers = true)]
[Application(AllowBackup = false)]
[UsedImplicitly]
public sealed class AndroidApplication : MvxAndroidApplication<Setup, App>
{
    public AndroidApplication(IntPtr javaReference, JniHandleOwnership transfer)
        : base(javaReference, transfer)
    {
        /* Required constructor */
    }
}
