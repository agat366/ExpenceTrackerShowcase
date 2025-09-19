using ExpenseTracker.Core;
using MvvmCross.Platforms.Ios.Core;

namespace ExpenseTracker.iOS;

[Preserve(AllMembers = true)]
[Register(nameof(AppDelegate))]
public sealed class AppDelegate : MvxApplicationDelegate<Setup, App>
{
    private static void Main(string[] args)
    {
        UIApplication.Main(args, null, typeof(AppDelegate));
    }
}
