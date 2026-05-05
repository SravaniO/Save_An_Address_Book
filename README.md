# Save An Address Book - Contact Management Application

A Windows Forms application for managing contacts with full CRUD (Create, Read, Update, Delete) functionality.

## Description

This is a desktop application built with C# and .NET 8.0 that allows users to manage a contact database. Contacts are stored in a text file with comma-separated values. The application provides a user-friendly interface for adding, updating, searching, and deleting contact information.

## Features

- **Add Contact**: Save new contacts with complete information
- **Update Contact**: Modify existing contact details
- **Delete Contact**: Remove contacts from the database
- **Search**: Find contacts by name (supports partial matching)
- **List View**: Browse and select contacts from a list
- **Auto-populate**: Click on a contact in the list to automatically fill the form fields

## Contact Information Fields

Each contact stores the following information:
- Name
- Street Address
- Postal Code
- Postal Address
- Telephone Number
- Email Address

## Technical Details

### Requirements

- **Platform**: Windows
- **Framework**: .NET 8.0
- **SDK**: Microsoft.NET.Sdk
- **UI Framework**: Windows Forms

### Project Structure

```
Save_An_Address_Book/
├── Save_An_Address_Book.sln          # Visual Studio solution file
└── Save_An_Address_Book/
    ├── Program.cs                     # Application entry point
    ├── Form1.cs                       # Main form logic
    ├── Form1.Designer.cs              # Form UI design
    ├── Contacts.cs                    # Contact data model
    └── Save_An_Address_Book.csproj    # Project configuration
```

### Data Storage

Contacts are stored in a plain text file named `contactsSravani.txt` in CSV format:
```
Name,StreetAddress,PostalCode,PostalAddress,TelePhone,Email
```

## How to Use

### Running the Application

1. Open the solution in Visual Studio 2022 or later
2. Build the solution (Ctrl + Shift + B)
3. Run the application (F5)

### Using the Application

**Adding a Contact:**
1. Fill in all contact fields in the form
2. Click the "Save" button
3. A confirmation message will appear

**Searching for a Contact:**
1. Enter a name (or part of a name) in the Name field
2. Click the "Search" button
3. Matching contacts will appear in the list

**Updating a Contact:**
1. Search for and select the contact from the list
2. Modify the desired fields
3. Click the "Update" button

**Deleting a Contact:**
1. Search for and select the contact from the list
2. Click the "Delete" button
3. A confirmation message will appear

## Building from Source

### Prerequisites

- Visual Studio 2022 or later
- .NET 8.0 SDK

### Build Instructions

```bash
# Clone or download the repository
cd Save_An_Address_Book

# Restore dependencies
dotnet restore

# Build the project
dotnet build

# Run the application
dotnet run --project Save_An_Address_Book/Save_An_Address_Book.csproj
```

## Notes

- This application is designed for Windows only due to the Windows Forms dependency
- Contact data is stored in plain text format (not encrypted)
- The application creates the data file automatically if it doesn't exist
- Telephone and postal codes are stored as integers

## License

Educational project for contact management.
