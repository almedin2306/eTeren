using eTeren.ML.Trainer;

const string WorkspaceFolderName = "eteren-trainer-workspace";

if (args.Length != 2)
{
    Console.Error.WriteLine("Usage: dotnet run --project backend/eTeren.ML.Trainer -- <data folder> <model file>");
    Console.Error.WriteLine("Example: dotnet run --project backend/eTeren.ML.Trainer -- data/proof models/species-model.zip");
    return 1;
}

var dataFolder = Path.GetFullPath(args[0]);
var modelFile = Path.GetFullPath(args[1]);
var workspaceFolder = Path.Combine(Path.GetTempPath(), WorkspaceFolderName);

var images = ImageDataset.Load(dataFolder);
new SpeciesModelTrainer().Train(images, modelFile, workspaceFolder);
return 0;
