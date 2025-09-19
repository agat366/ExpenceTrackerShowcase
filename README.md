# Expense Tracker App

This expense tracker app allows users to track their expenses and manage their budgets.
Users can add, edit, and delete expenses, categorise them, and view them in a list.

## Features

The app includes the following features:

- Creating new transactions with date, amount, and category
- Editing and deleting existing transactions
- Attaching images or PDF documents to transactions
- Using a predefined list of categories for easy transaction categorisation
- Currency formatting for amounts based on device localisation
- Support for dark mode and accessibility font sizes

| Transactions list iOS                                                                                          | Transaction details iOS                                                                                        | Transactions list Android                                                                                          | Transaction details Android                                                                                        |
|----------------------------------------------------------------------------------------------------------------|----------------------------------------------------------------------------------------------------------------|--------------------------------------------------------------------------------------------------------------------|--------------------------------------------------------------------------------------------------------------------|
| ![iOS 1](https://user-images.githubusercontent.com/4447833/236823441-07d3cd79-19ca-46ce-b289-262fb75914a9.png) | ![iOS 2](https://user-images.githubusercontent.com/4447833/236823484-2f7dfd67-7389-4376-bc08-73d7bcaa7c7e.png) | ![Android 1](https://user-images.githubusercontent.com/4447833/236825622-69be3b05-c9ce-4cd7-b2c7-608df11d7d98.jpg) | ![Android 2](https://user-images.githubusercontent.com/4447833/236825663-24a10636-f381-40a8-8a07-c21fd083e00a.jpg) |

## Tech stack

The app is built using .NET and the following technologies:

- .NET 8 (iOS & Android)
- [MvvmCross](https://github.com/MvvmCross/MvvmCross)
- [Realm](https://github.com/realm/realm-dotnet)

## Development guidelines

1. We are a remote-first team and prefer asynchronous communication via issues and PRs.\
2. We use [GitHub Issues](https://github.com/features/issues) to manage tickets; the assigned ticket is usually ready to start working on.
3. We follow the [GitHub flow](https://docs.github.com/get-started/quickstart/github-flow) branch management model and generate branch names using the [GitHub issues UI](https://docs.github.com/issues/tracking-your-work-with-issues/creating-a-branch-for-an-issue).
4. We use merged PRs to create internal release notes, so the PR title should mirror the corresponding issue title and contain a link to that issue. 
5. We appreciate reviewers’ time and encourage including helpful information in the PR body: what change is made, why it was made, how it was tested, and any visual proofs. 
6. We aim to reduce WIP, improve code quality, and expect PRs to include only one self-contained change. 
7. If you have several dependent PRs, ensure the system remains functional after each merge.
8. When your PR is ready, perform an informal self-review, then request a review from @coderabbitai. Treat AI feedback the same as human reviews.
9. When your PR is approved by AI, ask @prin53 for a formal review, and address or discuss any proposed changes.

While the app architecture is simplified, we value continuous improvement and welcome contributions beyond the scope of the given issues. Feel free to open new issues suggesting enhancements to architecture, functionality, performance, or user experience.

## Assessment guidelines

You will be asked to complete five small tasks to finish this technical assessment.

Evaluation criteria:
1. Technical solutions, including knowledge of .NET iOS and Android, native APIs, implementation quality, and integration with the codebase. 
2. Code style and consistency, including adherence to coding conventions, naming conventions, and formatting. 
3. Workflow adoption, including use of asynchronous communication, git, PRs, and issues.