/*
 * File Name: Program.cs
 * Description: Runs the application's main loop, loading and saving anniversary data and routing user 
 *              commands (select, add, list upcoming, quit) to the right action.
 * Date Created: 2026-07-06
 * Author: Milana Meftakhutdinova (ID: 1198436)
 */

using System.Text.Json;

namespace MilanaAnniversaryMinder
{
    internal class Program
    {
        // File paths for the persisted anniversary data and its JSON schema
        private static readonly string SampleDataFile = Path.Combine(AppContext.BaseDirectory, "anniversarySampleData.json");
        private static readonly string SchemaFile = Path.Combine(AppContext.BaseDirectory, "anniversarySchema.json");

        // Collection of all loaded anniversaries and the shared output - input manager
        private static List<Anniversary> anniversaryList = new List<Anniversary>();
        private static OutputManager outputManager = new OutputManager();

        // Controls whether the main loop keeps running
        private static bool isRunning = true;

        static void Main()
        {
            LoadAnniversaryData();

            outputManager.OutputAllAnniversaries(anniversaryList);

            while (isRunning)
            {
                // Storing validated user input
                string userInput = ValidateUserInput();

                // Selecting an anniversary by number
                if (int.TryParse(userInput, out int selectedAnniversary) && selectedAnniversary >= 1 && selectedAnniversary <= anniversaryList.Count)
                {
                    int anniversaryIndex = selectedAnniversary - 1;

                    // If user selects a number from a list of anniversaries
                    outputManager.SelectAnniversary(anniversaryList, anniversaryIndex, SchemaFile);

                    // Persist any edits made while viewing/editing this anniversary
                    SaveAnniversaryData();

                    // Return to the main menu
                    outputManager.ClearAll();
                    outputManager.OutputAllAnniversaries(anniversaryList);
                }
                else if (int.TryParse(userInput, out selectedAnniversary))
                {
                    outputManager.ClearAll();
                    Console.WriteLine($"'{selectedAnniversary}' is not a valid option.");
                }
                else
                {
                    // Use switch statement to select an option
                    switch (Char.ToUpper(userInput[0]))
                    {
                        // Add new anniversary
                        case 'N':
                            Anniversary? newAnniversary = outputManager.AddNewAnniversary(SchemaFile);

                            // If the user successfully entered valid data, save it and
                            // navigate back to the all anniversaries list
                            if (newAnniversary != null)
                            {
                                anniversaryList.Add(newAnniversary);
                                SaveAnniversaryData();
                            }

                            outputManager.ClearAll();
                            outputManager.OutputAllAnniversaries(anniversaryList);
                            break;

                        // List upcoming anniversaries
                        case 'U':
                            outputManager.OutputUpcomingAnniversaries(anniversaryList);

                            outputManager.ClearAll();
                            outputManager.OutputAllAnniversaries(anniversaryList);
                            break;

                        // Quit
                        case 'X':
                            isRunning = false;
                            break;
                    }
                }
            }
        }


        // Loads the anniversary list from disk or starts with an empty
        // collection if the file doesn't exist or can't be read
        private static void LoadAnniversaryData()
        {
            try
            {
                // If file exists, it loads the anniversary list from disk
                if (File.Exists(SampleDataFile))
                {
                    string json = File.ReadAllText(SampleDataFile);

                    anniversaryList = JsonSerializer.Deserialize<List<Anniversary>>(json) ?? new List<Anniversary>();

                    Console.WriteLine($"Loaded {anniversaryList.Count} anniversary records.");
                }
                else
                {
                    // If the file doesn't exist or can't be read, it starts with an empty collection
                    anniversaryList = new List<Anniversary>();

                    Console.WriteLine("No file found. Starting with an empty collection.");
                }
            }
            catch (IOException)
            {
                Console.WriteLine("ERROR: Can't open the JSON file.");
                anniversaryList = new List<Anniversary>();
            }
            catch (Exception e)
            {
                Console.WriteLine($"Unexpected error: {e.Message}");
                anniversaryList = new List<Anniversary>();
            }
        }


        // Repeatedly prompts the user to enter a recognized command (N, U or X)
        // or a valid anniversary number, redrawing the error
        private static string ValidateUserInput()
        {
            bool isError = false;

            while (true)
            {
                // Read user input
                Console.Write("Enter a command: ");
                string input = (Console.ReadLine() ?? "").Trim().ToUpper();

                // Validate user input. Letters N, U or X
                if (input == "N" || input == "U" || input == "X")
                {
                    if (isError)
                    {
                        outputManager.ClearSingleLine(1);
                        Console.Write($"\nEnter a command: {input}");
                    }

                    return input;
                }

                // Validate user input. Number above 0 is entered
                if (int.TryParse(input, out int selection))
                {
                    if (selection >= 1 && selection <= anniversaryList.Count)
                    {
                        if (isError)
                        {
                            outputManager.ClearSingleLine(1);
                            Console.Write($"\nEnter a command: {input}");
                        }

                        return input;
                    }
                }

                // Remove the previous error message if necessary
                outputManager.ClearSingleLine(isError ? 2 : 1);

                Console.WriteLine($"Invalid user input: '{input}'. Choose one of the commands above or enter a valid number.");
                isError = true;
            }
        }


        // Writes the current in memory anniversary list back out to the data file
        private static void SaveAnniversaryData()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(anniversaryList, options);

                File.WriteAllText(SampleDataFile, json);
            }
            catch (IOException)
            {
                Console.WriteLine("ERROR: Can't save to the JSON file.");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Unexpected error: {e.Message}");
            }
        }
    }
}