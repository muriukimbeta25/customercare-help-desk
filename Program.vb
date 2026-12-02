Option Strict On
Option Explicit On
Imports System
Imports System.Collections.Generic

Module Program
    ' LOGIN VARIABLES
    Private username As String = ""
    ' String: usernames contain text, numbers and possibly symbols.
    Private password As String = ""
    ' String: passwords are character sequences; this is temporary input only.
    Private loginSuccessful As Boolean
    ' Boolean: login either succeeds (True) or fails (False).

    ' CUSTOMER VARIABLES
    Private customerId As Integer
    ' Integer: customer ID is a whole-number identifier.
    Private customerName As String = ""
    ' String: names contain letters and spaces.
    Private customerEmail As String = ""
    ' String: email addresses contain text and symbols such as @.
    Private customerPhone As String = ""
    ' String: phone numbers are identifiers, not quantities. String preserves
    ' leading zeroes and + signs; Integer/Long are numeric types.

    ' TICKET VARIABLES
    Private ticketId As Integer
    ' Integer: ticket ID is a whole-number identifier.
    Private ticketTitle As String = ""
    ' String: the title is text.
    Private ticketDescription As String = ""
    ' String: descriptions contain words and sentences.
    Private ticketPriority As String = ""
    ' String: priority is a label: Low, Medium, High or Urgent.
    Private ticketStatus As String = "Open"
    ' String: status is a text label such as Open or Resolved.
    Private dateCreated As DateTime
    ' DateTime: stores the ticket creation date and time.

    ' AGENT ASSIGNMENT VARIABLES
    Private agentId As Integer
    ' Integer: agent ID is a whole-number identifier.
    Private agentName As String = ""
    ' String: an agent's name is text.
    Private assignedAgent As String = "Unassigned"
    ' String: stores the assigned agent's name.

    ' RESPONSE AND RESOLUTION VARIABLES
    Private firstResponseTime As DateTime
    ' DateTime: records when the first response was made.
    Private responseDurationMinutes As Double
    ' Double: elapsed response time may include fractions of a minute.
    Private resolutionTime As DateTime
    ' DateTime: records when the ticket was resolved.
    Private resolutionDurationHours As Double
    ' Double: resolution duration may include decimal hours.
    Private isResolved As Boolean
    ' Boolean: a ticket is either resolved (True) or not (False).

    Private ReadOnly tickets As New List(Of SupportTicket)

    Sub Main()
        Console.WriteLine("CUSTOMER SUPPORT / HELPDESK SYSTEM - PHASE ONE")
        If Not Login() Then
            Console.WriteLine("Login failed.")
            Return
        End If

        Dim choice As String = ""
        Do
            Console.WriteLine()
            Console.WriteLine("1. Create ticket")
            Console.WriteLine("2. View tickets")
            Console.WriteLine("3. Assign ticket to agent")
            Console.WriteLine("4. Record first response")
            Console.WriteLine("5. Resolve ticket")
            Console.WriteLine("6. Exit")
            Console.Write("Choose: ")
            choice = If(Console.ReadLine(), "").Trim()

            Select Case choice
                Case "1" : CreateTicket()
                Case "2" : ViewTickets()
                Case "3" : AssignAgent()
                Case "4" : RecordResponse()
                Case "5" : ResolveTicket()
                Case "6" : Console.WriteLine("Goodbye.")
                Case Else : Console.WriteLine("Choose a number from 1 to 6.")
            End Select
        Loop While choice <> "6"
    End Sub

    Private Function Login() As Boolean
        Console.WriteLine()
        Console.Write("Username: ")
        username = If(Console.ReadLine(), "")
        Console.Write("Password: ")
        password = If(Console.ReadLine(), "")
        ' Demonstration-only credentials. Production systems need secure password hashing.
        loginSuccessful = (username = "admin" AndAlso password = "Helpdesk@123")
        If loginSuccessful Then Console.WriteLine("Welcome, " & username & ".")
        Return loginSuccessful
    End Function

    Private Sub CreateTicket()
        customerId += 1
        ticketId += 1
        Console.Write("Customer name: ")
        customerName = If(Console.ReadLine(), "")
        Console.Write("Customer email: ")
        customerEmail = If(Console.ReadLine(), "")
        Console.Write("Customer phone: ")
        customerPhone = If(Console.ReadLine(), "")
        Console.Write("Issue title: ")
        ticketTitle = If(Console.ReadLine(), "")
        Console.Write("Issue description: ")
        ticketDescription = If(Console.ReadLine(), "")
        Console.Write("Priority (Low/Medium/High/Urgent): ")
        ticketPriority = If(Console.ReadLine(), "").Trim()

        Dim priorities As String() = {"Low", "Medium", "High", "Urgent"}
        Dim matched As String = Array.Find(priorities,
            Function(p) p.Equals(ticketPriority, StringComparison.OrdinalIgnoreCase))
        If matched Is Nothing Then
            Console.WriteLine("Invalid priority. Ticket not created.")
            ticketId -= 1
            customerId -= 1
            Return
        End If

        ticketPriority = matched
        dateCreated = DateTime.Now
        ticketStatus = "Open"
        assignedAgent = "Unassigned"

        tickets.Add(New SupportTicket With {
            .TicketId = ticketId, .CustomerId = customerId,
            .CustomerName = customerName, .CustomerEmail = customerEmail,
            .CustomerPhone = customerPhone, .Title = ticketTitle,
            .Description = ticketDescription, .Priority = ticketPriority,
            .Status = ticketStatus, .DateCreated = dateCreated,
            .AssignedAgent = assignedAgent
        })
        Console.WriteLine("Ticket created. Ticket ID: " & ticketId)
    End Sub

    Private Function SelectTicket() As SupportTicket
        Console.Write("Enter ticket ID: ")
        Dim id As Integer
        If Integer.TryParse(Console.ReadLine(), id) Then
            Return tickets.Find(Function(t) t.TicketId = id)
        End If
        Return Nothing
    End Function

    Private Sub ViewTickets()
        If tickets.Count = 0 Then
            Console.WriteLine("No tickets recorded.")
            Return
        End If
        For Each t As SupportTicket In tickets
            Console.WriteLine("------------------------------")
            Console.WriteLine("Ticket: " & t.TicketId & " | " & t.Title)
            Console.WriteLine("Customer: " & t.CustomerName & " | Phone: " & t.CustomerPhone)
            Console.WriteLine("Priority: " & t.Priority & " | Status: " & t.Status)
            Console.WriteLine("Agent: " & t.AssignedAgent)
            Console.WriteLine("Created: " & t.DateCreated)
            If t.FirstResponseTime.HasValue Then
                Console.WriteLine("First response: " & t.FirstResponseTime.Value)
                Console.WriteLine("Response minutes: " & t.ResponseDurationMinutes.ToString("0.##"))
            End If
            If t.ResolutionTime.HasValue Then
                Console.WriteLine("Resolved: " & t.ResolutionTime.Value)
                Console.WriteLine("Resolution hours: " & t.ResolutionDurationHours.ToString("0.##"))
            End If
        Next
    End Sub

    Private Sub AssignAgent()
        Dim t As SupportTicket = SelectTicket()
        If t Is Nothing Then
            Console.WriteLine("Ticket not found.")
            Return
        End If
        Console.Write("Agent ID: ")
        If Not Integer.TryParse(Console.ReadLine(), agentId) Then
            Console.WriteLine("Invalid agent ID.")
            Return
        End If
        Console.Write("Agent name: ")
        agentName = If(Console.ReadLine(), "").Trim()
        If agentName = "" Then
            Console.WriteLine("Agent name is required.")
            Return
        End If
        assignedAgent = agentName
        t.AgentId = agentId
        t.AssignedAgent = assignedAgent
        t.Status = "In Progress"
        Console.WriteLine("Ticket assigned.")
    End Sub

    Private Sub RecordResponse()
        Dim t As SupportTicket = SelectTicket()
        If t Is Nothing Then
            Console.WriteLine("Ticket not found.")
            Return
        End If
        If t.FirstResponseTime.HasValue Then
            Console.WriteLine("First response already recorded.")
            Return
        End If
        firstResponseTime = DateTime.Now
        responseDurationMinutes = (firstResponseTime - t.DateCreated).TotalMinutes
        t.FirstResponseTime = firstResponseTime
        t.ResponseDurationMinutes = responseDurationMinutes
        Console.WriteLine("First response recorded: " & responseDurationMinutes.ToString("0.##") & " minutes.")
    End Sub

    Private Sub ResolveTicket()
        Dim t As SupportTicket = SelectTicket()
        If t Is Nothing Then
            Console.WriteLine("Ticket not found.")
            Return
        End If
        If t.ResolutionTime.HasValue Then
            Console.WriteLine("Ticket is already resolved.")
            Return
        End If
        resolutionTime = DateTime.Now
        resolutionDurationHours = (resolutionTime - t.DateCreated).TotalHours
        isResolved = True
        t.ResolutionTime = resolutionTime
        t.ResolutionDurationHours = resolutionDurationHours
        t.IsResolved = isResolved
        t.Status = "Resolved"
        Console.WriteLine("Ticket resolved in " & resolutionDurationHours.ToString("0.##") & " hours.")
    End Sub
End Module

Public Class SupportTicket
    Public Property TicketId As Integer
    Public Property CustomerId As Integer
    Public Property CustomerName As String = ""
    Public Property CustomerEmail As String = ""
    Public Property CustomerPhone As String = ""
    Public Property Title As String = ""
    Public Property Description As String = ""
    Public Property Priority As String = ""
    Public Property Status As String = ""
    Public Property DateCreated As DateTime
    Public Property AssignedAgent As String = ""
    Public Property AgentId As Integer
    Public Property FirstResponseTime As DateTime?
    Public Property ResponseDurationMinutes As Double
    Public Property ResolutionTime As DateTime?
    Public Property ResolutionDurationHours As Double
    Public Property IsResolved As Boolean
End Class
