Anniversary Minder
------------------

Project Contents
-> AnniversarySchema.json
    JSON Schema defining the structure and validation rules for an Anniversary object
-> anniversaries.json
    Sample JSON data file (array of Anniversary objects) conforming to the schema
-> *.sln / *.csproj
    Visual Studio solution and C# console project


Features:
1. View all existing anniversaries in a numbered summary list (Name(s), Date, Type)
2. View upcoming anniversaries — anything occurring within the next 14 days, including a calculated Years field (years elapsed since the original date)
3. Add a new anniversary record
4. Edit an existing anniversary record
5. Delete an existing anniversary record
6. Schema validation on every add/edit — invalid entries must be corrected before they're accepted
7. Persistent storage — all changes are saved back to the JSON data file at the end of the session


Requirements:
Visual Studio 2022 (17.8+) or later, or the .NET 9 SDK / .NET 10 SDK with any code editor
.NET 9 or .NET 10 runtime/SDK (project targets one of these)
NuGet package: Newtonsoft.Json (for JSON parsing/serialization)
NuGet package: Newtonsoft.Json.Schema (for JSON Schema validation)


Usage:
1. Enter a number to select an anniversary and view/edit/delete it
2. Press N to add a new anniversary
3. Press U to view anniversaries happening in the next two weeks
4. Press X to quit (saving any changes back to the JSON file)