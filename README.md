# Customer Support / Helpdesk System

A VB.NET console project implementing Phase One operations.

## Included operations
1. Login
2. Create a support ticket
3. Set priority (Low, Medium, High, Urgent)
4. View tickets
5. Assign tickets to agents
6. Record first response and response duration
7. Resolve tickets and calculate resolution duration

## Files
- `CustomerSupportHelpdesk.vbproj` — VB.NET project definition
- `Program.vb` — runnable Phase One program
- `variables.txt` — naming convention, grouped variables and data-type comments

## Run
Install the .NET 8 SDK, open a terminal in this folder, then run:

```bash
dotnet run
```

## Demo login
- Username: `admin`
- Password: `Helpdesk@123`

These are demonstration credentials only. Do not use fixed credentials in a deployed system.

## Current limitation
Tickets are stored in memory only. They disappear when the application closes.
Database storage and production-grade authentication can be added in a later phase.
