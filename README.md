# CyberSecurity Awareness Chatbot

## Overview

The CyberSecurity Awareness Chatbot is a Windows Forms application developed in C# to educate South African citizens about common cybersecurity threats and safe online practices. The chatbot provides cybersecurity tips, task management features, a cybersecurity quiz, sentiment detection, activity logging, and MySQL database integration for task storage.

## Features

### Part 2 Features

* Graphical User Interface (Windows Forms)
* Cybersecurity keyword recognition
* Dynamic and random chatbot responses
* Memory and recall functionality
* Sentiment detection
* Conversation flow management
* Error handling for unknown inputs

### Part 3 Features

* Cybersecurity task assistant
* MySQL database integration
* Persistent task storage
* Cybersecurity quiz game
* NLP-style keyword detection
* Activity logging
* Task completion tracking

## Technologies Used

* C#
* .NET Windows Forms
* MySQL
* MySQL Workbench
* Visual Studio 2022
* GitHub

## Project Structure

```text
CyberSecurityAwarenessBot
│
├── Form1.cs
├── ChatbotEngine.cs
├── TaskManager.cs
├── DatabaseManager.cs
├── MemoryManager.cs
├── ActivityLogger.cs
├── NLPProcessor.cs
├── QuizManager.cs
├── SentimentAnalyzer.cs
├── Program.cs
└── README.md
```

## Installation and Setup

### Prerequisites

Before running the application, ensure the following software is installed:

* Visual Studio 2022
* MySQL Server
* MySQL Workbench
* .NET Framework / .NET SDK

### Clone the Repository

```bash
git clone https://github.com/YOUR_USERNAME/CyberSecurityAwarenessBot.git
```

Open the project:

```bash
cd CyberSecurityAwarenessBot
```

Open the solution file in Visual Studio.

## Database Setup

### Create Database

Open MySQL Workbench and execute:

```sql
CREATE DATABASE CyberSecurityBotDB;
```

### Use Database

```sql
USE CyberSecurityBotDB;
```

### Create Tasks Table

```sql
CREATE TABLE Tasks
(
    Id INT PRIMARY KEY AUTO_INCREMENT,
    Title VARCHAR(255) NOT NULL,
    Description VARCHAR(255),
    ReminderDate VARCHAR(255),
    IsCompleted BOOLEAN DEFAULT FALSE,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);
```

### Configure Connection String

Open DatabaseManager.cs and update the connection string if required:

```csharp
private string connectionString =
"server=localhost;database=CyberSecurityBotDB;uid=root;pwd=YOURPASSWORD;";
```

## Running the Application

1. Open the solution in Visual Studio.
2. Build the project.
3. Press F5 or click Start.
4. The chatbot GUI will launch.

## Usage Instructions

### Greeting

Examples:

```text
hello
hi
how are you
who made you
what is your purpose
```

### Cybersecurity Topics

Examples:

```text
password
password safety
phishing
privacy
scam
```

The chatbot will provide cybersecurity advice and educational tips.

### Memory Feature

Store information:

```text
my name is John
```

Recall information:

```text
what is my name
```

Store interests:

```text
i like privacy
```

### Task Assistant

Add a task:

```text
add task update password
```

View tasks:

```text
show tasks
```

Delete a task:

```text
delete task 1
```

Complete a task:

```text
complete task 1
```

### Quiz Feature

Start quiz:

```text
start quiz
```

Answer questions directly in the chat interface.

### Activity Log

View recent actions:

```text
show activity log
```

or

```text
what have you done for me
```

## Example Interaction

```text
User: hello

Bot: Hello! I'm your CyberSecurity Awareness Assistant.

User: add task update password

Bot: Task added successfully.

User: show tasks

Bot:
1. update password

User: start quiz

Bot: Question 1...
```

## Error Handling

If the chatbot does not understand a request, it responds with:

```text
I’m not sure I understand. Please rephrase.
```

The application is designed to prevent crashes from unexpected input.

## Future Improvements

* Advanced NLP processing
* Email reminder notifications
* User accounts and authentication
* Enhanced cybersecurity learning modules
* Cloud database integration

## Author

Developed as part of the CyberSecurity Awareness Chatbot project for academic purposes.

## GitHub Repository

Replace the link below with your repository URL:

```text
https://github.com/YOUR_USERNAME/CyberSecurityAwarenessBot
```
