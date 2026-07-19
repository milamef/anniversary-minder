/*
 * File Name: OutputManager.cs
 * Description: Handles all console display and user input for viewing, adding, editing, deleting, and 
 *              listing anniversaries; also included JSON schema validation against the entered data.
 * Date Created: 2026-07-06
 * Author: Milana Meftakhutdinova (ID: 1198436)
 */

using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Schema;
using System.Numerics;

namespace MilanaAnniversaryMinder
{
    internal class OutputManager
    {
        // Banner strings printed at the top of each screen
        private const string appNameAllAnniversaries =
            "+---------------------------------------------------------------------------+\n" +
            "|                 ANNIVERSARY MINDER ~ All Anniversaries                    |\n" +
            "+---------------------------------------------------------------------------+";

        private const string appNameAddAnniversary =
            "+---------------------------------------------------------------------------+\n" +
            "|               ANNIVERSARY MINDER ~ Add a New Anniversary                  |\n" +
            "+---------------------------------------------------------------------------+";

        private const string appNameSelectedAnniversary =
            "+---------------------------------------------------------------------------+\n" +
            "|                ANNIVERSARY MINDER ~ Selected Anniversary                  |\n" +
            "+---------------------------------------------------------------------------+";

        private const string appNameEditSelectedAnniversary =
            "+---------------------------------------------------------------------------+\n" +
            "|              ANNIVERSARY MINDER ~ Edit Selected Anniversary               |\n" +
            "+---------------------------------------------------------------------------+";

        private const string appNameUpcomingAnniversaries =
            "+---------------------------------------------------------------------------+\n" +
            "|   ANNIVERSARY MINDER ~ Anniversaries Happening In The Next Two Weeks      |\n" +
            "+---------------------------------------------------------------------------+";

        private const string appNameDeleteAnniversary =
            "+---------------------------------------------------------------------------+\n" +
            "|            ANNIVERSARY MINDER ~ Delete Selected Anniversary               |\n" +
            "+---------------------------------------------------------------------------+";


        // Message shown when a list has no anniversaries to display
        private const string noRecords =
            "| There are currently no saved anniversaries.                               |";


        // Static command menus displayed to the user on each screen
        private const string mainCommands =
            "+---------------------------------------------------------------------------+\n" +
            "| Press # from the above list to select an entry.                           |\n" +
            "| Press N to add a new anniversary.                                         |\n" +
            "| Press U to list upcoming anniversaries.                                   |\n" +
            "| Press X to quit.                                                          |\n" +
            "+---------------------------------------------------------------------------+";

        private const string selectedAnniversaryCommands =
            "+---------------------------------------------------------------------------+\n" +
            "| Press E to edit this anniversary.                                         |\n" +
            "| Press D to delete this anniversary.                                       |\n" +
            "| Press M to return to the main menu.                                       |\n" +
            "+---------------------------------------------------------------------------+";


        // Displays the banner, a table of every anniversary in the list and the main command menu
        public void OutputAllAnniversaries(List<Anniversary> list)
        {
            // Display name of the application and headers for future anniversary records
            Console.WriteLine(appNameAllAnniversaries);

            Console.WriteLine($"{"| "}{"#",-5}{"Name(s)",-37}{"Date",-16}{"Type", -16}{"|"}");
            Console.WriteLine("+---------------------------------------------------------------------------+");

            // If there are no anniversaries, print the message
            if (list.Count == 0)
            {
                Console.WriteLine(noRecords);
            }

            // List existing anniversaries' name, date and type
            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine($"{"| "}{i + 1}.   {list[i].Celebrants,-37}{list[i].AnniversaryDate,-16}{list[i].AnniversaryType,-16}{"|"}");
            }

            // Display available commands
            Console.WriteLine(mainCommands);
        }


        // Blanks out the given number of lines above the cursor and moves the cursor back up
        // It is used to erase a stale error message before printing a new one
        public void ClearSingleLine(int numOfLines)
        {
            if (numOfLines <= 0)
                return;

            int currentRow = Console.GetCursorPosition().Top;
            string emptyRow = new string(' ', Console.WindowWidth);

            // Overwrite each of the needed lines with blank spaces
            for (int i = 0; i <= numOfLines; i++)
            {
                Console.SetCursorPosition(0, currentRow - i);
                Console.Write(emptyRow);
            }

            // Leave the cursor ready to write a fresh line
            Console.SetCursorPosition(0, currentRow - numOfLines);
        }


        // Clears the entire console screen
        public void ClearAll()
        {
            Console.Clear();
        }


        // Displays a single anniversary's details in a loop, letting the user
        // edit (E), delete (D) or return to the main menu (M)
        public void SelectAnniversary(List<Anniversary> anniversaryList, int n, string schemaFilePath)
        {
            {
                // Clear the console and print application name
                ClearAll();
                Console.WriteLine(appNameSelectedAnniversary);

                Anniversary anniversaryView = anniversaryList[n];

                // Display data of selected anniversary
                Console.WriteLine($"|  {"Names:",-15} {anniversaryView.Celebrants, -57}|");
                Console.WriteLine($"|  {"Date:",-15} {anniversaryView.AnniversaryDate, -57}|");
                Console.WriteLine($"|  {"Type:",-15} {anniversaryView.AnniversaryType,-57}|");
                Console.WriteLine($"|  {"Description:",-15} {anniversaryView.Description,-57}|");
                Console.WriteLine($"|  {"Email:",-15} {anniversaryView.Email,-57}|");
                Console.WriteLine($"|  {"Phone:",-15} {anniversaryView.Phone,-57}|");
                Console.WriteLine($"|  {"Address:",-15} {anniversaryView.Address.StreetAddress,-57}|");

                string addressLine2 = $"{anniversaryView.Address.Municipality} {anniversaryView.Address.Province} {anniversaryView.Address.PostalCode}".Trim();
                Console.WriteLine($"|  {"",-15} {addressLine2,-57}|");

                Console.WriteLine(selectedAnniversaryCommands);

                // Read the user's chosen action for this anniversary
                Console.Write("Enter a command: ");
                string input = (Console.ReadLine() ?? "").Trim().ToUpper();

                switch (input)
                {
                    // Edit selected anniversary
                    case "E":
                        EditSelectedAnniversary(anniversaryView, schemaFilePath);
                        break;

                    // Delete selected anniversary
                    case "D":
                        DeleteSelectedAnniversary(anniversaryList, n);
                        break;

                    // Return to the main menu
                    case "M":
                        break;
                }
            }
        }


        // Lets the user update any field of an existing anniversary, keeping the current
        // value for anything left blank, then validates and loops until the data is valid
        public void EditSelectedAnniversary(Anniversary anniversary, string schemaFilePath)
        {
            while (true)
            {
                // Clear the console and print application name
                ClearAll();
                Console.WriteLine(appNameEditSelectedAnniversary);

                // Give the user instructions
                Console.WriteLine("KEY-IN NEW values for any field, or PRESS ENTER to accept the current field value...\n");

                // Prompt for each field, show its current value, blank input keeps it unchanged
                anniversary.Celebrants = PromptForFieldEdit("Name(s)", anniversary.Celebrants, required: true);
                anniversary.AnniversaryType = PromptForFieldEdit("Anniversary Type", anniversary.AnniversaryType, required: true);
                anniversary.Description = PromptForFieldEdit("Description", anniversary.Description);
                anniversary.AnniversaryDate = PromptForFieldEdit("Anniversary Date (yyyy-mm-dd)", anniversary.AnniversaryDate, required: true);
                anniversary.Email = PromptForFieldEdit("Email", anniversary.Email);
                anniversary.Phone = PromptForFieldEdit("Phone #", anniversary.Phone);
                anniversary.Address.StreetAddress = PromptForFieldEdit("Street Address", anniversary.Address.StreetAddress);
                anniversary.Address.Municipality = PromptForFieldEdit("Municipality", anniversary.Address.Municipality);
                anniversary.Address.Province = PromptForFieldEdit("Province", anniversary.Address.Province);
                anniversary.Address.PostalCode = PromptForFieldEdit("Postal Code", anniversary.Address.PostalCode);

                // Validate user input against the JSON schema
                List<string> errors = ValidateAnniversary(anniversary, schemaFilePath);

                // If there are no validation errors, the edit is complete
                if (errors.Count == 0)
                {
                    return;
                }

                // Display schema validation errors and let the user correct their input
                Console.WriteLine("\nThe following validation errors occured...\n");

                for (int i = 0; i < errors.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {errors[i]}\n");
                }

                Console.WriteLine("ERROR: Invalid anniversary information entered. Press any key to make corrections.");
                Console.ReadKey(true);
            }
        }


        // Prompts for a field during editing, showing its current value in quotes
        // Pressing Enter with no input keeps the current value unchanged
        private string PromptForFieldEdit(string label, string currentValue, bool required = false)
        {
            string input;

            do
            {
                Console.Write($"{label} \"{currentValue}\": ");
                input = (Console.ReadLine() ?? "").Trim();

                if (string.IsNullOrWhiteSpace(input))
                {
                    input = currentValue;
                }

                if (required && string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("This field is required. Please enter a value.");
                }
            }
            while (required && string.IsNullOrWhiteSpace(input));

            return input;
        }


        // Prompts the user to confirm deleting the selected anniversary
        // 'Y' or 'y' removes it from the list, any other answer (including 'N' or 'n') leaves the list unchanged
        public void DeleteSelectedAnniversary(List<Anniversary> anniversaryList, int n)
        {
            Anniversary anniversary = anniversaryList[n];

            // Clear the console and print the delete confirmation header
            ClearAll();
            Console.WriteLine(appNameDeleteAnniversary);

            // Confirmation message before deleting (either answer returns to the all anniversaries list)
            Console.Write($"Delete \"{anniversary.AnniversaryType}\" anniversary for \"{anniversary.Celebrants}\"? (Y/N): ");
            
            string input = (Console.ReadLine() ?? "").Trim().ToUpper();

            if (input == "Y")
            {
                anniversaryList.RemoveAt(n);
            }
        }


        // Collects input for a new anniversary, validates it against the JSON schema
        // and loops until the entered data passes validation
        public Anniversary? AddNewAnniversary(string schemaFilePath)
        {
            Anniversary anniversary = new Anniversary();

            while (true)
            {
                // Clear the console and print application name
                ClearAll();
                Console.WriteLine(appNameAddAnniversary);

                // Give the user instructions
                Console.WriteLine("Please key-in values for the following fields...");

                // Collect the fields for the new anniversary
                anniversary.Celebrants = PromptForField("Name(s): ", required: true);
                anniversary.AnniversaryType = PromptForField("Anniversary Type: ", required: true);
                anniversary.Description = PromptForField("Description: ");
                anniversary.AnniversaryDate = PromptForField("Anniversary Date (yyyy-mm-dd): ", required: true);
                anniversary.Email = PromptForField("Email: ");
                anniversary.Phone = PromptForField("Phone #: ");
                anniversary.Address.StreetAddress = PromptForField("Street Address: ");
                anniversary.Address.Municipality = PromptForField("Municipality: ");
                anniversary.Address.Province = PromptForField("Province: ");
                anniversary.Address.PostalCode = PromptForField("Postal Code: ");

                // Validate user input against the JSON schema
                List<string> errors = ValidateAnniversary(anniversary, schemaFilePath);

                // If there are no validation errors, then we can save the new anniversary
                if (errors.Count == 0)
                {
                    return anniversary;
                }

                // Display schema validation errors and let the user correct their input
                Console.WriteLine("\nThe following validation errors occured...\n");

                for (int i = 0; i < errors.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {errors[i]}\n");
                }

                Console.WriteLine("ERROR: Invalid anniversary information entered. Press any key to make corrections.");
                Console.ReadKey(true);
            }
        }


        // Prompts for a single field, prompting again if a required field is left blank
        private string PromptForField(string label, bool required = false)
        {
            string input;

            do
            {
                Console.Write(label);
                input = (Console.ReadLine() ?? "").Trim();

                if (required && string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("This field is required. Please enter a value.");
                }
            }
            while (required && string.IsNullOrWhiteSpace(input));

            return input;
        }


        // Validates an anniversary against the JSON schema file and returns a list of
        //  error messages (empty list means the anniversary is valid)
        private List<string> ValidateAnniversary(Anniversary anniversary, string schemaFilePath)
        {
            List<string> errorMessages = new List<string>();

            try
            {
                string schemaJson = File.ReadAllText(schemaFilePath);
                JSchema schema = JSchema.Parse(schemaJson);

                JObject jsonObject = BuildJsonForValidation(anniversary);

                jsonObject.IsValid(schema, out IList<string> validationErrors);

                foreach (string error in validationErrors)
                {
                    errorMessages.Add(error);
                }
            }
            catch (IOException)
            {
                errorMessages.Add($"ERROR: Can't open the schema file '{schemaFilePath}'.");
            }
            catch (Exception e)
            {
                errorMessages.Add($"Unexpected validation error: {e.Message}");
            }

            return errorMessages;
        }


        // Displays anniversaries occurring within the next two weeks, along with
        // how many years will have elapsed by their next occurrence
        public void OutputUpcomingAnniversaries(List<Anniversary> list)
        {
            // Clear the console and print application name
            ClearAll();
            Console.WriteLine(appNameUpcomingAnniversaries);

            Console.WriteLine($"{"| "}{"#",-5}{"Name(s)",-30}{"Date",-13}{"Type",-13}{"Years",-13}{"|"}");
            Console.WriteLine("+---------------------------------------------------------------------------+");

            // Only anniversaries occurring within the next two weeks
            List<Anniversary> upcoming = GetUpcomingAnniversaries(list);

            // If there are no upcoming anniversaries print the message
            if (upcoming.Count == 0)
            {
                Console.WriteLine(noRecords);
                Console.WriteLine("+---------------------------------------------------------------------------+");
            }

            // List upcoming anniversaries' name, date, type and years
            for (int i = 0; i < upcoming.Count; i++)
            {
                int years = GetYearsElapsed(upcoming[i].AnniversaryDate);

                Console.WriteLine($"{"| "}{i + 1}.   {upcoming[i].Celebrants,-30}{upcoming[i].AnniversaryDate,-13}{upcoming[i].AnniversaryType,-13}{years,-13}{"|"}");
            }
            Console.WriteLine("+---------------------------------------------------------------------------+");
            Console.WriteLine("\n\nPress any key to return to the main menu.");
            Console.ReadKey(true);
        }


        // Returns anniversaries whose next occurrence (month - day, wrapping into next year
        // if it's already passed this year) falls within the next 14 days
        private List<Anniversary> GetUpcomingAnniversaries(List<Anniversary> list)
        {
            List<Anniversary> upcoming = new List<Anniversary>();
            DateTime today = DateTime.Today;

            foreach (Anniversary a in list)
            {
                try
                {
                    if (!DateTime.TryParse(a.AnniversaryDate, out DateTime originalDate))
                        continue;

                    // Project the original month - day onto the current year to find the next occurrence
                    DateTime nextOccurrence = new DateTime(today.Year, originalDate.Month, originalDate.Day);

                    // If that date has already passed this year, it next happens next year
                    if (nextOccurrence < today)
                    {
                        nextOccurrence = nextOccurrence.AddYears(1);
                    }

                    int daysUntil = (nextOccurrence - today).Days;

                    if (daysUntil >= 0 && daysUntil <= 14)
                    {
                        upcoming.Add(a);
                    }
                }
                catch (ArgumentOutOfRangeException)
                {
                    // Skip dates that don't exist in the current year
                }
            }

            return upcoming;
        }


        // Returns how many years will have elapsed as of the next occurrence of the anniversary
        private int GetYearsElapsed(string anniversaryDateStr)
        {
            if (!DateTime.TryParse(anniversaryDateStr, out DateTime originalDate))
                return 0;

            DateTime today = DateTime.Today;

            try
            {
                DateTime nextOccurrence = new DateTime(today.Year, originalDate.Month, originalDate.Day);

                if (nextOccurrence < today)
                {
                    nextOccurrence = nextOccurrence.AddYears(1);
                }

                return nextOccurrence.Year - originalDate.Year;
            }
            catch (ArgumentOutOfRangeException)
            {
                return today.Year - originalDate.Year;
            }
        }


        // Builds a JObject from an anniversary, omitting empty optional fields so that
        // blank entries aren't checked against formats - patterns they were never meant to satisfy
        private JObject BuildJsonForValidation(Anniversary a)
        {
            JObject obj = new JObject
            {
                ["Celebrants"] = a.Celebrants,
                ["AnniversaryDate"] = a.AnniversaryDate,
                ["AnniversaryType"] = a.AnniversaryType
            };

            if (!string.IsNullOrWhiteSpace(a.Description))
                obj["Description"] = a.Description;

            if (!string.IsNullOrWhiteSpace(a.Email))
                obj["Email"] = a.Email;

            if (!string.IsNullOrWhiteSpace(a.Phone))
                obj["Phone"] = a.Phone;

            // Only include the address if at least one of its parts was filled in
            bool hasAddress = !string.IsNullOrWhiteSpace(a.Address.StreetAddress) ||
                               !string.IsNullOrWhiteSpace(a.Address.Municipality) ||
                               !string.IsNullOrWhiteSpace(a.Address.Province) ||
                               !string.IsNullOrWhiteSpace(a.Address.PostalCode);

            if (hasAddress)
            {
                JObject addr = new JObject();

                if (!string.IsNullOrWhiteSpace(a.Address.StreetAddress))
                    addr["StreetAddress"] = a.Address.StreetAddress;

                if (!string.IsNullOrWhiteSpace(a.Address.Municipality))
                    addr["Municipality"] = a.Address.Municipality;

                if (!string.IsNullOrWhiteSpace(a.Address.Province))
                    addr["Province"] = a.Address.Province;

                if (!string.IsNullOrWhiteSpace(a.Address.PostalCode))
                    addr["PostalCode"] = a.Address.PostalCode;

                obj["Address"] = addr;
            }

            return obj;
        }
    }
}
