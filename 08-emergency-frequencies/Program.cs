string signal = "SCARLET";
string instruction = "";

// TODO: Lag switch med kombinerte case-labels.

switch (signal)
{
    case "RED" or "CRIMSON" or "SCARLET": 
    instruction = "Evacuate deck";
    break;

    case "AMBER" or "YELLOW":
    instruction = "Prepare crew";
    break;

    case "GREEN":
    instruction = "No emergency";
    break;

    default:
        Console.WriteLine("Unknown signal");
        break;
}
Console.WriteLine(instruction);