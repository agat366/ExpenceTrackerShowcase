using JetBrains.Annotations;
using MvvmCross.Platforms.Android.Views;
using Realms;

namespace ExpenseTracker.Droid.Activities;

[Preserve(AllMembers = true)]
[Activity(
    Label = "Expense Tracker",
    Theme = "@style/Theme.MaterialComponents.Light.NoActionBar",
    NoHistory = true,
    MainLauncher = true
)]
[UsedImplicitly]
public sealed class StartActivity : MvxStartActivity;
