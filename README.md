# Anniversary Minder

## Description

A C# console application for managing anniversary records such as birthdays and weddings. Uses JSON Schema validation to ensure accurate data, supports adding, editing, and deleting records, and provides a 14-day upcoming anniversaries view with automatic years-elapsed calculations.

## Project Contents

```
-> AnniversarySchema.json
    JSON Schema defining the structure and validation rules for an Anniversary object

-> anniversaries.json
    Sample JSON data file (array of Anniversary objects) conforming to the schema

-> *.sln / *.csproj
    Visual Studio solution and C# console project
```

## Features

1. **View all existing anniversaries**

   * Displays a numbered summary list containing:

     * Name(s)
     * Date
     * Type

2. **View upcoming anniversaries**

   * Displays anniversaries occurring within the next 14 days.
   * Includes a calculated **Years** field showing the number of years elapsed since the original date.

3. **Add a new anniversary record**

4. **Edit an existing anniversary record**

5. **Delete an existing anniversary record**

6. **Schema validation on every add/edit**

   * Invalid entries must be corrected before they are accepted.

7. **Persistent storage**

   * All changes are saved back to the JSON data file at the end of the session.

---

## Requirements

* **Visual Studio 2022 (17.8+)** or later
  **or**
* **.NET 9 SDK / .NET 10 SDK** with any code editor

### Framework

* .NET 9 or .NET 10 runtime/SDK

### NuGet Packages

* `Newtonsoft.Json`

  * Used for JSON parsing and serialization.

* `Newtonsoft.Json.Schema`

  * Used for JSON Schema validation.

---

## Usage

1. Enter a number to select an anniversary and view, edit, or delete it.
2. Press **N** to add a new anniversary.
3. Press **U** to view anniversaries happening in the next two weeks.
4. Press **X** to quit and save any changes back to the JSON file.
