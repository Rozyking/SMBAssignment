using NLog;
string path = Directory.GetCurrentDirectory() + "//nlog.xml";

// create instance of Logger
var logger = LogManager.Setup().LoadConfigurationFromFile(path).GetCurrentClassLogger();

logger.Info("Program started");

string file = "smb.csv";
// make sure movie file exists
if (!File.Exists(file))
{
    logger.Error("File does not exist: {File}", file);
}
else
{
    // create parallel lists of character details
    // lists are used since we do not know number of lines of data
    List<UInt64> Ids = [];
    List<string> Names = [];
    List<string?> Descriptions = [];
    List<string?> Species = [];
    List<string?> GameAppearance = [];
    List<int> YearAppearance = [];

    // to populate the lists with data, read from the data file
    try
    {
        StreamReader sr = new(file);
        // first line contains column headers
        sr.ReadLine();
        while (!sr.EndOfStream)
        {
            string? line = sr.ReadLine();
            if (line is not null)
            {
                // character details are separated with comma(,)
                string[] characterDetails = line.Split(',');
                // 1st array element contains id
                Ids.Add(UInt64.Parse(characterDetails[0]));
                // 2nd array element contains character name
                Names.Add(characterDetails[1]);
                // 3rd array element contains character description
                Descriptions.Add(characterDetails[2]);
                // 4th array element contains character species
                Species.Add(characterDetails[3]);
                // 5th array element contains game where character first appeared
                GameAppearance.Add(characterDetails[4]);
                // 6th array element contains int for year when character appeared
                YearAppearance.Add(Convert.ToInt32(characterDetails[5]));
            }
        }
        sr.Close();
    }
    catch (Exception ex)
    {
        logger.Error(ex.Message);
    }

    string? choice;
    do
    {
        // display choices to user
        Console.WriteLine("1) Add Character");
        Console.WriteLine("2) Display All Characters");
        Console.WriteLine("Enter to quit");

        // input selection
        choice = Console.ReadLine();
        logger.Info("User choice: {Choice}", choice);

        if (choice == "1")
        {
            // Add Character
            Console.WriteLine("Enter new character name: ");
            string? Name = Console.ReadLine();
            if (!string.IsNullOrEmpty(Name))
            {
                // check for duplicate name
                List<string> LowerCaseNames = Names.ConvertAll(n => n.ToLower());
                if (LowerCaseNames.Contains(Name.ToLower()))
                {
                    logger.Info($"Duplicate name {Name}");
                }
                else
                {
                    // generate id - use max value in Ids + 1
                    UInt64 Id = Ids.Max() + 1;

                    // input character description
                    Console.WriteLine("Enter description: ");
                    string? Description = Console.ReadLine();


                    // input character species
                    Console.WriteLine("Enter character species: ");
                    string? Specie = Console.ReadLine();

                    // input character game
                    Console.WriteLine("Enter character game: ");
                    string? Game = Console.ReadLine();

                    // input character year
                    Console.WriteLine("Enter character appearance year: ");
                    int Year = Convert.ToInt32(Console.ReadLine());

                    // Console.WriteLine($"{Id}, {Name}, {Description}, {Specie}, {Game}, {Year}");
                    
                    // create file from data
                    StreamWriter sw = new(file, true);
                    sw.WriteLine($"{Id},{Name},{Description},{Specie},{Game},{Year}");
                    sw.Close();
                    // add new character details to Lists
                    Ids.Add(Id);
                    Names.Add(Name);
                    Descriptions.Add(Description);
                    Species.Add(Specie);
                    GameAppearance.Add(Game);
                    YearAppearance.Add(Year);

                    // log transaction
                    logger.Info($"Character id {Id} added");
                }
            }
            else
            {
                logger.Error("You must enter a name");
            }

        }
        else if (choice == "2")
        {
            // loop thru Lists
            for (int i = 0; i < Ids.Count; i++)
            {
                // display character details
                Console.WriteLine($"Id: {Ids[i]}");
                Console.WriteLine($"Name: {Names[i]}");
                Console.WriteLine($"Description: {Descriptions[i]}");
                Console.WriteLine($"Species: {Species[i]}");
                Console.WriteLine($"First Game Appearance: {GameAppearance[i]}");
                Console.WriteLine($"Year of Appearance: {YearAppearance[i]}");
                Console.WriteLine();
            }
        }
    } while (choice == "1" || choice == "2");
}

logger.Info("Program ended");
