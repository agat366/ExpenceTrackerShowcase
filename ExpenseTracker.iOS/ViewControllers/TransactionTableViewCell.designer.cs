// WARNING
//
// This file has been generated automatically by Rider IDE
//   to store outlets and actions made in Xcode.
// If it is removed, they will be lost.
// Manual changes to this file may not be handled correctly.
//
using Foundation;
using System.CodeDom.Compiler;

namespace ExpenseTracker.iOS.ViewControllers
{
	[Register ("TransactionTableViewCell")]
	partial class TransactionTableViewCell
	{
		[Outlet]
		UIKit.UILabel _amountLabel { get; set; }

		[Outlet]
		UIKit.UILabel _categoryLabel { get; set; }

		[Outlet]
		UIKit.UILabel _dateLabel { get; set; }

		void ReleaseDesignerOutlets ()
		{
			if (_amountLabel != null) {
				_amountLabel.Dispose ();
				_amountLabel = null;
			}

			if (_dateLabel != null) {
				_dateLabel.Dispose ();
				_dateLabel = null;
			}

			if (_categoryLabel != null) {
				_categoryLabel.Dispose ();
				_categoryLabel = null;
			}

		}
	}
}
