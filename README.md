# Educational Planner

A desktop application built with C# and SQLite for managing educational information — courses, assignments, exams, and weekly schedules — with a simple graphical interface using Windows Forms.

## Features

- Course Management — register, edit, delete, and view courses (course name, instructor, class day, and time)
- Assignment/Project Management — register, edit, delete, and view assignments (title, related course, due date, and description)
- Exam Management — register, edit, delete, and view exams (course, date, time, and location)
- Weekly Schedule — automatically displays the weekly class schedule based on registered courses, keeping schedule data in sync with the Courses section (no duplicate data entry)
- Persistent local data storage using SQLite

## Technologies Used

- C# — Windows Forms application
- SQLite — local database (Education.db)
  - SQLiteConnection for connecting to the database
  - SQLiteCommand for executing SQL statements
  - SQLiteDataAdapter for transferring data
  - DataGridView for displaying records
- Full CRUD operations (Create, Read, Update, Delete) implemented across all sections

## Database Structure

| Table      | Fields                                      |
|------------|----------------------------------------------|
| Courses  | Id, CourseName, Teacher, Day, Time           |
| Tasks    | Id, Title, Course, Date, Description         |
| Exams    | Id, Course, Date, Time, Location             |
| Schedule | Id, Course, Day, Time, Teacher               |

## Application Structure

- Main Form — central menu for accessing all sections
- Course Management Form
- Assignment/Project Management Form
- Exam Management Form
- Weekly Schedule Form

## How to Run

1. Clone this repository:
2. Open the solution file (.sln) in Visual Studio
3. Restore NuGet packages if needed (right-click solution → Restore NuGet Packages)
4. Build and run the project (F5)

> The database file (Education.db) is created automatically and stored locally — no additional setup required.

## Challenges & Solutions

During development, several issues were identified and resolved:
- Data being reset on every app restart → fixed by preventing the database file from being recreated each run
- Multiple database file copies → fixed by using a single shared database across all forms
- Forms working independently with no shared data → connected the Courses form and Weekly Schedule form so schedule data updates automatically
- Tab key navigation order issues → fixed using the TabIndex property
- Errors when running the executable outside the project folder → fixed the database file path handling

## Future Improvements

- User login/authentication system (admin vs. student roles)
- Search functionality
- Reporting and statistics
- More advanced data management features

## Project Context

This project was developed as a university assignment for the Advanced Programming course, focused on practicing Windows Forms UI design, SQLite database integration, and full CRUD operations.

## Author

Built by [mardydy58-dev](https://github.com/mardydy58-dev)
