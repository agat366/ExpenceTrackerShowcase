// WARNING
//
// This file has been generated automatically by Rider IDE
//   to store outlets and actions made in Xcode.
// If it is removed, they will be lost.
// Manual changes to this file may not be handled correctly.
//
using ExpenseTracker.iOS.Controls;
using Foundation;
using System.CodeDom.Compiler;
using UIKit;

namespace ExpenseTracker.iOS.ViewControllers
{
    [Register("TransactionViewController")]
    partial class TransactionViewController
    {
        [Outlet]
        EditableInputCell _editAmountTableViewCell { get; set; }

        [Outlet]
        EditableInputCell _editCategoryTableViewCell { get; set; }

        [Outlet]
        EditableInputCell _editDateTableViewCell { get; set; }

        [Outlet]
        UIKit.UIView _editTransactionTypeView { get; set; }

        [Outlet]
        UIKit.UISegmentedControl _editTransactionType { get; set; }

        void ReleaseDesignerOutlets()
        {
            if (_editAmountTableViewCell != null)
            {
                _editAmountTableViewCell.Dispose();
                _editAmountTableViewCell = null;
            }

            if (_editCategoryTableViewCell != null)
            {
                _editCategoryTableViewCell.Dispose();
                _editCategoryTableViewCell = null;
            }

            if (_editDateTableViewCell != null)
            {
                _editDateTableViewCell.Dispose();
                _editDateTableViewCell = null;
            }

            if (_editTransactionTypeView != null)
            {
                _editTransactionTypeView.Dispose();
                _editTransactionTypeView = null;
            }

            if (_editTransactionType != null)
            {
                _editTransactionType.Dispose();
                _editTransactionType = null;
            }

        }
    }
}