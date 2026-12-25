# TaskTrackerApp

TaskTracker - CLI-utility written entirely on C# that can help track your tasks and manage TO-DO list. This is my [roadmap.sh](https://roadmap.sh/projects/task-tracker) project for training programming skills. It's implementing almost all of the requirements listed on main page of project site:
1. [x] Add, Update, and Delete tasks
2. [x] Mark a task as in progress or done
3. [x] List all tasks
4. [x] List all tasks specified by task status (TO-Do\In progress\Done)
5. [x] Stores all the data in tasks.json and loads data from this file if needed
6. [ ] Do not use any external libraries or frameworks:
    - Uses "[Newtonsoft.JSON](https://www.newtonsoft.com/json)" instead of System.Text.Json for the sake of convenience
    - Uses "[Spectre.Console](https://spectreconsole.net/)" for printing tables to the console

# Architecture
The app is separated to **frontend** and **backend** and represents C# solution with the two corresponding projects. *TaskTrackerApp.Core* (ClassLibrary) contains all the business logic and data structures, meanwhile *TaskTrackerApp.CLI* (ConsoleApp) has entry point and interacts with user directly via commands. Parse command line arguments and error handle are carried out through methods and classes in *System.CommandLine* namespace.

# Usage
Just move `tast-cli.exe` to the separate directory and open terminal in it. You can already use it or run `task-cli.exe --help` to show usage information:
```
Description:
    Task Tracker CLI App

Usage:
    task-cli [command] [options]

Options:
    -?, -h, --help  Show help and usage information
    --version       Show version information

Commands:
    add <description>              Adds new task and marks it as Todo.
    update <id> <description>      Updates task description with specified id.
    delete <id>                    Deletes task with specified id.
    mark-done <id>                 Marks task with specified id as "Done"
    mark-in-progress <id>          Marks task with specified id as "InProgress"
    list <done|in-progress|todo>   Displays all tasks with specified status. If no status flag provided, shows all the 
                                   existing tasks.
```
# Building from source
Download and install latest [.NET SDK 11.0](https://dotnet.microsoft.com/download/dotnet/thank-you/sdk-11.0.101-windows-x64-installer), then clone my repo and build it:
```
cd TaskTrackerApp.CLI
dotnet publish
```
So you will see the path to the built exe-file.